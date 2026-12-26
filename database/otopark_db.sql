--
-- PostgreSQL database dump
--

\restrict N5IrLjGvEBbdvfZIXApmg7QM0VQCCalbE7xAPmOcV4iaBCYEl6GjlqEqQULHctX

-- Dumped from database version 16.15
-- Dumped by pg_dump version 16.15

-- Started on 2026-12-26 15:18:33

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- TOC entry 248 (class 1255 OID 65542)
-- Name: fn_abonelik_dagilim_raporu(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.fn_abonelik_dagilim_raporu() RETURNS TABLE(paket_adi character varying, sure_tipi character varying, aktif_abone_sayisi bigint, toplam_gelir numeric)
    LANGUAGE plpgsql
    AS $$
BEGIN
    RETURN QUERY
    SELECT 
        ap.paket_adi,
        ap.sure_tipi,
        COUNT(a.abonelik_id) FILTER (WHERE a.durum = 'Aktif') AS aktif_abone_sayisi,
        COALESCE(SUM(a.odenen_tutar), 0) AS toplam_gelir
    FROM AbonelikPaketi ap
    LEFT JOIN AbonelikBasvurusu ab ON ap.paket_id = ab.paket_id
    LEFT JOIN Abonelik a ON ab.basvuru_id = a.basvuru_id
    GROUP BY ap.paket_id, ap.paket_adi, ap.sure_tipi
    ORDER BY aktif_abone_sayisi DESC;
END;
$$;


ALTER FUNCTION public.fn_abonelik_dagilim_raporu() OWNER TO postgres;

--
-- TOC entry 233 (class 1255 OID 65536)
-- Name: fn_arac_giris_cikis_yonet(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.fn_arac_giris_cikis_yonet() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
DECLARE
    mevcut_durum VARCHAR(20);
    abone_mi INT;
    kalis_saat NUMERIC;
BEGIN
    IF TG_OP = 'INSERT' THEN
        SELECT durum INTO mevcut_durum FROM ParkYeri WHERE park_yeri_id = NEW.park_yeri_id;
        
        IF mevcut_durum IN ('Dolu', 'Bakimda') THEN
            RAISE EXCEPTION 'Seçilen park yeri şu an uygun değil (Durum: %)!', mevcut_durum;
        END IF;

        UPDATE ParkYeri SET durum = 'Dolu' WHERE park_yeri_id = NEW.park_yeri_id;
        RETURN NEW;
    END IF;

    IF TG_OP = 'UPDATE' AND OLD.cikis_zamani IS NULL AND NEW.cikis_zamani IS NOT NULL THEN
        SELECT COUNT(*) INTO abone_mi
        FROM Abonelik a
        JOIN AbonelikBasvurusu ab ON a.basvuru_id = ab.basvuru_id
        WHERE ab.arac_id = NEW.arac_id AND a.durum = 'Aktif';

        IF abone_mi > 0 THEN
            NEW.ucret := 0;
        ELSE
            kalis_saat := GREATEST(1, CEIL(EXTRACT(EPOCH FROM (NEW.cikis_zamani - NEW.giris_zamani)) / 3600.0));
            NEW.ucret := kalis_saat * 50.00;
        END IF;

        IF EXISTS (SELECT 1 FROM Abonelik WHERE park_yeri_id = NEW.park_yeri_id AND durum = 'Aktif') THEN
            UPDATE ParkYeri SET durum = 'Rezerve' WHERE park_yeri_id = NEW.park_yeri_id;
        ELSE
            UPDATE ParkYeri SET durum = 'Bos' WHERE park_yeri_id = NEW.park_yeri_id;
        END IF;

        RETURN NEW;
    END IF;

    RETURN NEW;
END;
$$;


ALTER FUNCTION public.fn_arac_giris_cikis_yonet() OWNER TO postgres;

--
-- TOC entry 245 (class 1255 OID 65538)
-- Name: fn_basvuru_onay_islem(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.fn_basvuru_onay_islem() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
DECLARE
    secilen_park_yeri_id INT;
    paket_sure_ay INT;
    paket_ucret NUMERIC(10, 2);
BEGIN
    IF OLD.durum = 'Beklemede' AND NEW.durum = 'Onaylandi' THEN
        SELECT park_yeri_id INTO secilen_park_yeri_id
        FROM ParkYeri
        WHERE durum = 'Bos'
          AND (NEW.tercih_blok_id IS NULL OR blok_id = NEW.tercih_blok_id)
        ORDER BY park_yeri_id ASC
        LIMIT 1;

        IF secilen_park_yeri_id IS NULL THEN
            RAISE EXCEPTION 'Seçilen blokta abonelik atanabilecek boş park yeri bulunmamaktadır!';
        END IF;

        SELECT sure_ay, ucret INTO paket_sure_ay, paket_ucret
        FROM AbonelikPaketi
        WHERE paket_id = NEW.paket_id;

        INSERT INTO Abonelik (basvuru_id, park_yeri_id, baslangic_tarihi, bitis_tarihi, odenen_tutar, durum)
        VALUES (
            NEW.basvuru_id,
            secilen_park_yeri_id,
            CURRENT_DATE,
            (CURRENT_DATE + (paket_sure_ay || ' months')::INTERVAL)::DATE,
            paket_ucret,
            'Aktif'
        );

        UPDATE ParkYeri SET durum = 'Rezerve' WHERE park_yeri_id = secilen_park_yeri_id;
        NEW.degerlendirme_tarihi := CURRENT_TIMESTAMP;

    ELSIF OLD.durum = 'Beklemede' AND NEW.durum = 'Reddedildi' THEN
        NEW.degerlendirme_tarihi := CURRENT_TIMESTAMP;
    END IF;

    RETURN NEW;
END;
$$;


ALTER FUNCTION public.fn_basvuru_onay_islem() OWNER TO postgres;

--
-- TOC entry 247 (class 1255 OID 65541)
-- Name: fn_blok_doluluk_raporu(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.fn_blok_doluluk_raporu() RETURNS TABLE(blok_adi character varying, toplam_kapasite integer, tanimli_yer bigint, dolu_yer_sayisi bigint, rezerve_yer_sayisi bigint, bos_yer_sayisi bigint, doluluk_orani numeric)
    LANGUAGE plpgsql
    AS $$
BEGIN
    RETURN QUERY
    SELECT 
        b.blok_adi,
        b.kapasite,
        COUNT(p.park_yeri_id) AS tanimli_yer,
        COUNT(p.park_yeri_id) FILTER (WHERE p.durum = 'Dolu') AS dolu_yer_sayisi,
        COUNT(p.park_yeri_id) FILTER (WHERE p.durum = 'Rezerve') AS rezerve_yer_sayisi,
        COUNT(p.park_yeri_id) FILTER (WHERE p.durum = 'Bos') AS bos_yer_sayisi,
        CASE 
            WHEN COUNT(p.park_yeri_id) = 0 THEN 0
            ELSE ROUND(
                (COUNT(p.park_yeri_id) FILTER (WHERE p.durum IN ('Dolu', 'Rezerve'))::NUMERIC / COUNT(p.park_yeri_id)) * 100, 
                2
            )
        END AS doluluk_orani
    FROM Blok b
    LEFT JOIN ParkYeri p ON b.blok_id = p.blok_id
    GROUP BY b.blok_id, b.blok_adi, b.kapasite
    ORDER BY b.blok_adi;
END;
$$;


ALTER FUNCTION public.fn_blok_doluluk_raporu() OWNER TO postgres;

--
-- TOC entry 246 (class 1255 OID 65540)
-- Name: sp_suresi_dolan_abonelikleri_guncelle(); Type: PROCEDURE; Schema: public; Owner: postgres
--

CREATE PROCEDURE public.sp_suresi_dolan_abonelikleri_guncelle()
    LANGUAGE plpgsql
    AS $$
BEGIN
    UPDATE ParkYeri
    SET durum = 'Bos'
    WHERE park_yeri_id IN (
        SELECT park_yeri_id FROM Abonelik
        WHERE bitis_tarihi < CURRENT_DATE AND durum = 'Aktif'
    ) AND durum = 'Rezerve';

    UPDATE Abonelik
    SET durum = 'Suresi Doldu'
    WHERE bitis_tarihi < CURRENT_DATE AND durum = 'Aktif';
END;
$$;


ALTER PROCEDURE public.sp_suresi_dolan_abonelikleri_guncelle() OWNER TO postgres;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- TOC entry 230 (class 1259 OID 49272)
-- Name: abonelik; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.abonelik (
    abonelik_id integer NOT NULL,
    basvuru_id integer NOT NULL,
    park_yeri_id integer NOT NULL,
    baslangic_tarihi date NOT NULL,
    bitis_tarihi date NOT NULL,
    odenen_tutar numeric(10,2) NOT NULL,
    durum character varying(20) DEFAULT 'Aktif'::character varying,
    CONSTRAINT abonelik_durum_check CHECK (((durum)::text = ANY ((ARRAY['Aktif'::character varying, 'Suresi Doldu'::character varying, 'Iptal'::character varying])::text[]))),
    CONSTRAINT abonelik_odenen_tutar_check CHECK ((odenen_tutar >= (0)::numeric))
);


ALTER TABLE public.abonelik OWNER TO postgres;

--
-- TOC entry 229 (class 1259 OID 49271)
-- Name: abonelik_abonelik_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.abonelik_abonelik_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.abonelik_abonelik_id_seq OWNER TO postgres;

--
-- TOC entry 5022 (class 0 OID 0)
-- Dependencies: 229
-- Name: abonelik_abonelik_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.abonelik_abonelik_id_seq OWNED BY public.abonelik.abonelik_id;


--
-- TOC entry 228 (class 1259 OID 49235)
-- Name: abonelikbasvurusu; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.abonelikbasvurusu (
    basvuru_id integer NOT NULL,
    musteri_id integer NOT NULL,
    arac_id integer NOT NULL,
    paket_id integer NOT NULL,
    tercih_blok_id integer,
    yonetici_id integer,
    basvuru_tarihi timestamp without time zone DEFAULT CURRENT_TIMESTAMP,
    durum character varying(20) DEFAULT 'Beklemede'::character varying,
    degerlendirme_tarihi timestamp without time zone,
    red_nedeni text,
    CONSTRAINT abonelikbasvurusu_durum_check CHECK (((durum)::text = ANY ((ARRAY['Beklemede'::character varying, 'Onaylandi'::character varying, 'Reddedildi'::character varying])::text[])))
);


ALTER TABLE public.abonelikbasvurusu OWNER TO postgres;

--
-- TOC entry 227 (class 1259 OID 49234)
-- Name: abonelikbasvurusu_basvuru_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.abonelikbasvurusu_basvuru_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.abonelikbasvurusu_basvuru_id_seq OWNER TO postgres;

--
-- TOC entry 5023 (class 0 OID 0)
-- Dependencies: 227
-- Name: abonelikbasvurusu_basvuru_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.abonelikbasvurusu_basvuru_id_seq OWNED BY public.abonelikbasvurusu.basvuru_id;


--
-- TOC entry 226 (class 1259 OID 49222)
-- Name: abonelikpaketi; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.abonelikpaketi (
    paket_id integer NOT NULL,
    paket_adi character varying(50) NOT NULL,
    sure_tipi character varying(15) NOT NULL,
    sure_ay integer NOT NULL,
    ucret numeric(10,2) NOT NULL,
    aciklama text,
    aktif_mi boolean DEFAULT true,
    CONSTRAINT abonelikpaketi_sure_ay_check CHECK ((sure_ay > 0)),
    CONSTRAINT abonelikpaketi_sure_tipi_check CHECK (((sure_tipi)::text = ANY ((ARRAY['Aylik'::character varying, 'Yillik'::character varying])::text[]))),
    CONSTRAINT abonelikpaketi_ucret_check CHECK ((ucret >= (0)::numeric))
);


ALTER TABLE public.abonelikpaketi OWNER TO postgres;

--
-- TOC entry 225 (class 1259 OID 49221)
-- Name: abonelikpaketi_paket_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.abonelikpaketi_paket_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.abonelikpaketi_paket_id_seq OWNER TO postgres;

--
-- TOC entry 5024 (class 0 OID 0)
-- Dependencies: 225
-- Name: abonelikpaketi_paket_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.abonelikpaketi_paket_id_seq OWNED BY public.abonelikpaketi.paket_id;


--
-- TOC entry 224 (class 1259 OID 49206)
-- Name: arac; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.arac (
    arac_id integer NOT NULL,
    musteri_id integer NOT NULL,
    plaka character varying(15) NOT NULL,
    marka character varying(30),
    model character varying(30),
    renk character varying(20),
    arac_tipi character varying(20) DEFAULT 'Otomobil'::character varying,
    kayit_tarihi timestamp without time zone DEFAULT CURRENT_TIMESTAMP
);


ALTER TABLE public.arac OWNER TO postgres;

--
-- TOC entry 223 (class 1259 OID 49205)
-- Name: arac_arac_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.arac_arac_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.arac_arac_id_seq OWNER TO postgres;

--
-- TOC entry 5025 (class 0 OID 0)
-- Dependencies: 223
-- Name: arac_arac_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.arac_arac_id_seq OWNED BY public.arac.arac_id;


--
-- TOC entry 220 (class 1259 OID 49173)
-- Name: blok; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.blok (
    blok_id integer NOT NULL,
    yonetici_id integer,
    blok_adi character varying(30) NOT NULL,
    konum character varying(100),
    kapasite integer NOT NULL,
    CONSTRAINT blok_kapasite_check CHECK ((kapasite > 0))
);


ALTER TABLE public.blok OWNER TO postgres;

--
-- TOC entry 219 (class 1259 OID 49172)
-- Name: blok_blok_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.blok_blok_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.blok_blok_id_seq OWNER TO postgres;

--
-- TOC entry 5026 (class 0 OID 0)
-- Dependencies: 219
-- Name: blok_blok_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.blok_blok_id_seq OWNED BY public.blok.blok_id;


--
-- TOC entry 232 (class 1259 OID 49294)
-- Name: giriscikiskaydi; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.giriscikiskaydi (
    hareket_id integer NOT NULL,
    arac_id integer,
    park_yeri_id integer NOT NULL,
    giris_onaylayan_id integer NOT NULL,
    cikis_onaylayan_id integer,
    plaka character varying(15) NOT NULL,
    giris_zamani timestamp without time zone DEFAULT CURRENT_TIMESTAMP,
    cikis_zamani timestamp without time zone,
    ucret numeric(10,2) DEFAULT 0,
    CONSTRAINT giriscikiskaydi_ucret_check CHECK ((ucret >= (0)::numeric))
);


ALTER TABLE public.giriscikiskaydi OWNER TO postgres;

--
-- TOC entry 231 (class 1259 OID 49293)
-- Name: giriscikiskaydi_hareket_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.giriscikiskaydi_hareket_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.giriscikiskaydi_hareket_id_seq OWNER TO postgres;

--
-- TOC entry 5027 (class 0 OID 0)
-- Dependencies: 231
-- Name: giriscikiskaydi_hareket_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.giriscikiskaydi_hareket_id_seq OWNED BY public.giriscikiskaydi.hareket_id;


--
-- TOC entry 216 (class 1259 OID 49154)
-- Name: musteri; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.musteri (
    musteri_id integer NOT NULL,
    ad character varying(50) NOT NULL,
    soyad character varying(50) NOT NULL,
    eposta character varying(100) NOT NULL,
    telefon character varying(15),
    sifre_hash character varying(255) NOT NULL,
    kayit_tarihi timestamp without time zone DEFAULT CURRENT_TIMESTAMP
);


ALTER TABLE public.musteri OWNER TO postgres;

--
-- TOC entry 215 (class 1259 OID 49153)
-- Name: musteri_musteri_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.musteri_musteri_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.musteri_musteri_id_seq OWNER TO postgres;

--
-- TOC entry 5028 (class 0 OID 0)
-- Dependencies: 215
-- Name: musteri_musteri_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.musteri_musteri_id_seq OWNED BY public.musteri.musteri_id;


--
-- TOC entry 218 (class 1259 OID 49164)
-- Name: otoparkyoneticisi; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.otoparkyoneticisi (
    yonetici_id integer NOT NULL,
    ad character varying(50) NOT NULL,
    soyad character varying(50) NOT NULL,
    eposta character varying(100) NOT NULL,
    telefon character varying(15),
    sifre_hash character varying(255) NOT NULL
);


ALTER TABLE public.otoparkyoneticisi OWNER TO postgres;

--
-- TOC entry 217 (class 1259 OID 49163)
-- Name: otoparkyoneticisi_yonetici_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.otoparkyoneticisi_yonetici_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.otoparkyoneticisi_yonetici_id_seq OWNER TO postgres;

--
-- TOC entry 5029 (class 0 OID 0)
-- Dependencies: 217
-- Name: otoparkyoneticisi_yonetici_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.otoparkyoneticisi_yonetici_id_seq OWNED BY public.otoparkyoneticisi.yonetici_id;


--
-- TOC entry 222 (class 1259 OID 49188)
-- Name: parkyeri; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.parkyeri (
    park_yeri_id integer NOT NULL,
    blok_id integer NOT NULL,
    yer_no character varying(15) NOT NULL,
    kat_no integer NOT NULL,
    yer_tipi character varying(20) DEFAULT 'Standart'::character varying,
    durum character varying(20) DEFAULT 'Bos'::character varying,
    CONSTRAINT parkyeri_durum_check CHECK (((durum)::text = ANY ((ARRAY['Bos'::character varying, 'Dolu'::character varying, 'Rezerve'::character varying, 'Bakimda'::character varying])::text[]))),
    CONSTRAINT parkyeri_yer_tipi_check CHECK (((yer_tipi)::text = ANY ((ARRAY['Standart'::character varying, 'Engelli'::character varying, 'Elektrikli'::character varying])::text[])))
);


ALTER TABLE public.parkyeri OWNER TO postgres;

--
-- TOC entry 221 (class 1259 OID 49187)
-- Name: parkyeri_park_yeri_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.parkyeri_park_yeri_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.parkyeri_park_yeri_id_seq OWNER TO postgres;

--
-- TOC entry 5030 (class 0 OID 0)
-- Dependencies: 221
-- Name: parkyeri_park_yeri_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.parkyeri_park_yeri_id_seq OWNED BY public.parkyeri.park_yeri_id;


--
-- TOC entry 4795 (class 2604 OID 49275)
-- Name: abonelik abonelik_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.abonelik ALTER COLUMN abonelik_id SET DEFAULT nextval('public.abonelik_abonelik_id_seq'::regclass);


--
-- TOC entry 4792 (class 2604 OID 49238)
-- Name: abonelikbasvurusu basvuru_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.abonelikbasvurusu ALTER COLUMN basvuru_id SET DEFAULT nextval('public.abonelikbasvurusu_basvuru_id_seq'::regclass);


--
-- TOC entry 4790 (class 2604 OID 49225)
-- Name: abonelikpaketi paket_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.abonelikpaketi ALTER COLUMN paket_id SET DEFAULT nextval('public.abonelikpaketi_paket_id_seq'::regclass);


--
-- TOC entry 4787 (class 2604 OID 49209)
-- Name: arac arac_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.arac ALTER COLUMN arac_id SET DEFAULT nextval('public.arac_arac_id_seq'::regclass);


--
-- TOC entry 4783 (class 2604 OID 49176)
-- Name: blok blok_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.blok ALTER COLUMN blok_id SET DEFAULT nextval('public.blok_blok_id_seq'::regclass);


--
-- TOC entry 4797 (class 2604 OID 49297)
-- Name: giriscikiskaydi hareket_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.giriscikiskaydi ALTER COLUMN hareket_id SET DEFAULT nextval('public.giriscikiskaydi_hareket_id_seq'::regclass);


--
-- TOC entry 4780 (class 2604 OID 49157)
-- Name: musteri musteri_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.musteri ALTER COLUMN musteri_id SET DEFAULT nextval('public.musteri_musteri_id_seq'::regclass);


--
-- TOC entry 4782 (class 2604 OID 49167)
-- Name: otoparkyoneticisi yonetici_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.otoparkyoneticisi ALTER COLUMN yonetici_id SET DEFAULT nextval('public.otoparkyoneticisi_yonetici_id_seq'::regclass);


--
-- TOC entry 4784 (class 2604 OID 49191)
-- Name: parkyeri park_yeri_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.parkyeri ALTER COLUMN park_yeri_id SET DEFAULT nextval('public.parkyeri_park_yeri_id_seq'::regclass);


--
-- TOC entry 5014 (class 0 OID 49272)
-- Dependencies: 230
-- Data for Name: abonelik; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.abonelik VALUES (1, 1, 1, '2026-12-11', '2027-01-11', 1500.00, 'Aktif');
INSERT INTO public.abonelik VALUES (2, 2, 4, '2026-12-11', '2027-12-11', 14000.00, 'Aktif');
INSERT INTO public.abonelik VALUES (3, 4, 6, '2026-12-26', '2027-12-26', 14000.00, 'Aktif');


--
-- TOC entry 5012 (class 0 OID 49235)
-- Dependencies: 228
-- Data for Name: abonelikbasvurusu; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.abonelikbasvurusu VALUES (1, 1, 1, 1, 1, 1, '2026-12-11 11:35:04.097769', 'Onaylandi', '2026-12-11 11:35:04.097769', NULL);
INSERT INTO public.abonelikbasvurusu VALUES (2, 2, 2, 2, 2, 1, '2026-12-11 11:35:04.097769', 'Onaylandi', '2026-12-11 14:43:50.771396', NULL);
INSERT INTO public.abonelikbasvurusu VALUES (3, 1, 4, 2, NULL, 1, '2026-12-11 14:58:34.991832', 'Reddedildi', '2026-12-11 14:59:46.140435', 'Araç uygun değil DENEME');
INSERT INTO public.abonelikbasvurusu VALUES (5, 1, 7, 1, 2, NULL, '2026-12-26 11:33:37.512911', 'Beklemede', NULL, NULL);
INSERT INTO public.abonelikbasvurusu VALUES (4, 2, 6, 2, NULL, 2, '2026-12-26 11:30:10.754917', 'Onaylandi', '2026-12-26 11:36:01.847783', NULL);


--
-- TOC entry 5010 (class 0 OID 49222)
-- Dependencies: 226
-- Data for Name: abonelikpaketi; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.abonelikpaketi VALUES (1, 'Aylık Standart Paket', 'Aylik', 1, 1500.00, '1 ay boyunca 7/24 sınırsız giriş-çıkış', true);
INSERT INTO public.abonelikpaketi VALUES (2, 'Yıllık Avantaj Paket', 'Yillik', 12, 14000.00, '12 ay sabit park yeri garantili abonelik', true);


--
-- TOC entry 5008 (class 0 OID 49206)
-- Dependencies: 224
-- Data for Name: arac; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.arac VALUES (1, 1, '06ANK123', 'Toyota', 'Corolla', 'Beyaz', 'Otomobil', '2026-12-11 11:35:04.097769');
INSERT INTO public.arac VALUES (2, 2, '34IST456', 'Renault', 'Megane', 'Gri', 'Otomobil', '2026-12-11 11:35:04.097769');
INSERT INTO public.arac VALUES (4, 1, '06ANK124', 'BMW', 'M3', 'Siyah', 'Otomobil', '2026-12-11 14:58:04.417881');
INSERT INTO public.arac VALUES (6, 2, '27 AGT 001', 'Ford', 'puma', 'mavi', 'Otomobil', '2026-12-26 11:29:50.738676');
INSERT INTO public.arac VALUES (7, 1, '27TT002', 'Audi', 'A5', 'beyaz', 'Otomobil', '2026-12-26 11:33:02.438705');


--
-- TOC entry 5004 (class 0 OID 49173)
-- Dependencies: 220
-- Data for Name: blok; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.blok VALUES (2, 1, 'B Blok', 'Kapalı Otopark -1. Kat', 30);
INSERT INTO public.blok VALUES (1, 1, 'A Blok', 'Ana Giriş Yanı - Açık Alan', 20);


--
-- TOC entry 5016 (class 0 OID 49294)
-- Dependencies: 232
-- Data for Name: giriscikiskaydi; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.giriscikiskaydi VALUES (1, NULL, 2, 1, 1, '06MIS999', '2026-12-11 11:35:04.097769', '2026-12-11 14:44:22.150678', 200.00);
INSERT INTO public.giriscikiskaydi VALUES (2, 4, 2, 1, NULL, '06ANK124', '2026-12-11 15:00:10.673688', NULL, 0.00);
INSERT INTO public.giriscikiskaydi VALUES (3, 2, 4, 1, NULL, '34IST456', '2026-12-11 15:00:21.008903', NULL, 0.00);
INSERT INTO public.giriscikiskaydi VALUES (5, NULL, 5, 1, 1, '27TT27', '2026-12-11 15:01:00.058719', '2026-12-11 15:01:13.407522', 50.00);
INSERT INTO public.giriscikiskaydi VALUES (6, 6, 5, 2, 2, '27 AGT 001', '2026-12-26 11:35:30.326765', '2026-12-26 11:41:08.193671', 0.00);
INSERT INTO public.giriscikiskaydi VALUES (7, 6, 12, 2, 2, '27 AGT 001', '2026-12-26 11:41:21.418438', '2026-12-26 11:41:30.801201', 0.00);
INSERT INTO public.giriscikiskaydi VALUES (8, 7, 12, 2, NULL, '27TT002', '2026-12-26 11:41:43.904378', NULL, 0.00);
INSERT INTO public.giriscikiskaydi VALUES (9, 1, 1, 2, NULL, '06ANK123', '2026-12-26 12:20:12.22705', NULL, 0.00);
INSERT INTO public.giriscikiskaydi VALUES (4, NULL, 3, 1, 2, '27AGT280', '2026-12-11 15:00:38.635681', '2026-12-26 12:21:17.559312', 17900.00);
INSERT INTO public.giriscikiskaydi VALUES (12, NULL, 8, 2, 2, '27TT004', '2026-12-26 14:53:29.136236', '2026-12-26 14:55:24.83002', 50.00);
INSERT INTO public.giriscikiskaydi VALUES (11, NULL, 3, 2, 2, '27 TT 004', '2026-12-26 14:52:26.939658', '2026-12-26 14:55:29.810343', 50.00);
INSERT INTO public.giriscikiskaydi VALUES (10, NULL, 11, 2, 2, '27 TT 003', '2026-12-26 12:22:49.328495', '2026-12-26 14:55:35.641855', 150.00);


--
-- TOC entry 5000 (class 0 OID 49154)
-- Dependencies: 216
-- Data for Name: musteri; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.musteri VALUES (1, 'Mehmet', 'Demir', 'mehmet@gmail.com', '05321112233', '1234', '2026-12-11 11:35:04.097769');
INSERT INTO public.musteri VALUES (2, 'Ayşe', 'Kaya', 'ayse@gmail.com', '05334445566', '1234', '2026-12-11 11:35:04.097769');


--
-- TOC entry 5002 (class 0 OID 49164)
-- Dependencies: 218
-- Data for Name: otoparkyoneticisi; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.otoparkyoneticisi VALUES (1, 'Osmancan', 'Küçdemir', 'admin@otopark.com', '05551112233', '1234');
INSERT INTO public.otoparkyoneticisi VALUES (2, 'Ahmet', 'Yılmaz', 'ahmet@otopark.com', '05554445566', '1234');


--
-- TOC entry 5006 (class 0 OID 49188)
-- Dependencies: 222
-- Data for Name: parkyeri; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.parkyeri VALUES (2, 1, 'A-02', 0, 'Standart', 'Dolu');
INSERT INTO public.parkyeri VALUES (4, 2, 'B-01', 0, 'Elektrikli', 'Dolu');
INSERT INTO public.parkyeri VALUES (6, 2, 'B-03', -1, 'Standart', 'Rezerve');
INSERT INTO public.parkyeri VALUES (5, 2, 'B-02', -1, 'Standart', 'Bos');
INSERT INTO public.parkyeri VALUES (12, 1, 'A-07', 1, 'Standart', 'Dolu');
INSERT INTO public.parkyeri VALUES (1, 1, 'A-01', 0, 'Standart', 'Dolu');
INSERT INTO public.parkyeri VALUES (8, 1, 'A-04', 0, 'Elektrikli', 'Bos');
INSERT INTO public.parkyeri VALUES (3, 1, 'A-03', 0, 'Engelli', 'Bos');
INSERT INTO public.parkyeri VALUES (11, 1, 'A-06', 1, 'Standart', 'Bos');
INSERT INTO public.parkyeri VALUES (14, 1, 'A-08', 1, 'Standart', 'Bos');
INSERT INTO public.parkyeri VALUES (10, 1, 'A-05', 1, 'Standart', 'Bakimda');


--
-- TOC entry 5031 (class 0 OID 0)
-- Dependencies: 229
-- Name: abonelik_abonelik_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.abonelik_abonelik_id_seq', 3, true);


--
-- TOC entry 5032 (class 0 OID 0)
-- Dependencies: 227
-- Name: abonelikbasvurusu_basvuru_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.abonelikbasvurusu_basvuru_id_seq', 5, true);


--
-- TOC entry 5033 (class 0 OID 0)
-- Dependencies: 225
-- Name: abonelikpaketi_paket_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.abonelikpaketi_paket_id_seq', 2, true);


--
-- TOC entry 5034 (class 0 OID 0)
-- Dependencies: 223
-- Name: arac_arac_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.arac_arac_id_seq', 7, true);


--
-- TOC entry 5035 (class 0 OID 0)
-- Dependencies: 219
-- Name: blok_blok_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.blok_blok_id_seq', 3, true);


--
-- TOC entry 5036 (class 0 OID 0)
-- Dependencies: 231
-- Name: giriscikiskaydi_hareket_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.giriscikiskaydi_hareket_id_seq', 12, true);


--
-- TOC entry 5037 (class 0 OID 0)
-- Dependencies: 215
-- Name: musteri_musteri_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.musteri_musteri_id_seq', 2, true);


--
-- TOC entry 5038 (class 0 OID 0)
-- Dependencies: 217
-- Name: otoparkyoneticisi_yonetici_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.otoparkyoneticisi_yonetici_id_seq', 2, true);


--
-- TOC entry 5039 (class 0 OID 0)
-- Dependencies: 221
-- Name: parkyeri_park_yeri_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.parkyeri_park_yeri_id_seq', 14, true);


--
-- TOC entry 4835 (class 2606 OID 49282)
-- Name: abonelik abonelik_basvuru_id_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.abonelik
    ADD CONSTRAINT abonelik_basvuru_id_key UNIQUE (basvuru_id);


--
-- TOC entry 4837 (class 2606 OID 49280)
-- Name: abonelik abonelik_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.abonelik
    ADD CONSTRAINT abonelik_pkey PRIMARY KEY (abonelik_id);


--
-- TOC entry 4833 (class 2606 OID 49245)
-- Name: abonelikbasvurusu abonelikbasvurusu_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.abonelikbasvurusu
    ADD CONSTRAINT abonelikbasvurusu_pkey PRIMARY KEY (basvuru_id);


--
-- TOC entry 4831 (class 2606 OID 49233)
-- Name: abonelikpaketi abonelikpaketi_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.abonelikpaketi
    ADD CONSTRAINT abonelikpaketi_pkey PRIMARY KEY (paket_id);


--
-- TOC entry 4827 (class 2606 OID 49213)
-- Name: arac arac_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.arac
    ADD CONSTRAINT arac_pkey PRIMARY KEY (arac_id);


--
-- TOC entry 4829 (class 2606 OID 49215)
-- Name: arac arac_plaka_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.arac
    ADD CONSTRAINT arac_plaka_key UNIQUE (plaka);


--
-- TOC entry 4819 (class 2606 OID 49181)
-- Name: blok blok_blok_adi_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.blok
    ADD CONSTRAINT blok_blok_adi_key UNIQUE (blok_adi);


--
-- TOC entry 4821 (class 2606 OID 49179)
-- Name: blok blok_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.blok
    ADD CONSTRAINT blok_pkey PRIMARY KEY (blok_id);


--
-- TOC entry 4839 (class 2606 OID 49302)
-- Name: giriscikiskaydi giriscikiskaydi_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.giriscikiskaydi
    ADD CONSTRAINT giriscikiskaydi_pkey PRIMARY KEY (hareket_id);


--
-- TOC entry 4811 (class 2606 OID 49162)
-- Name: musteri musteri_eposta_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.musteri
    ADD CONSTRAINT musteri_eposta_key UNIQUE (eposta);


--
-- TOC entry 4813 (class 2606 OID 49160)
-- Name: musteri musteri_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.musteri
    ADD CONSTRAINT musteri_pkey PRIMARY KEY (musteri_id);


--
-- TOC entry 4815 (class 2606 OID 49171)
-- Name: otoparkyoneticisi otoparkyoneticisi_eposta_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.otoparkyoneticisi
    ADD CONSTRAINT otoparkyoneticisi_eposta_key UNIQUE (eposta);


--
-- TOC entry 4817 (class 2606 OID 49169)
-- Name: otoparkyoneticisi otoparkyoneticisi_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.otoparkyoneticisi
    ADD CONSTRAINT otoparkyoneticisi_pkey PRIMARY KEY (yonetici_id);


--
-- TOC entry 4823 (class 2606 OID 49199)
-- Name: parkyeri parkyeri_blok_id_yer_no_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.parkyeri
    ADD CONSTRAINT parkyeri_blok_id_yer_no_key UNIQUE (blok_id, yer_no);


--
-- TOC entry 4825 (class 2606 OID 49197)
-- Name: parkyeri parkyeri_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.parkyeri
    ADD CONSTRAINT parkyeri_pkey PRIMARY KEY (park_yeri_id);


--
-- TOC entry 4855 (class 2620 OID 65537)
-- Name: giriscikiskaydi trg_arac_giris_cikis; Type: TRIGGER; Schema: public; Owner: postgres
--

CREATE TRIGGER trg_arac_giris_cikis BEFORE INSERT OR UPDATE ON public.giriscikiskaydi FOR EACH ROW EXECUTE FUNCTION public.fn_arac_giris_cikis_yonet();


--
-- TOC entry 4854 (class 2620 OID 65539)
-- Name: abonelikbasvurusu trg_basvuru_onay; Type: TRIGGER; Schema: public; Owner: postgres
--

CREATE TRIGGER trg_basvuru_onay BEFORE UPDATE ON public.abonelikbasvurusu FOR EACH ROW EXECUTE FUNCTION public.fn_basvuru_onay_islem();


--
-- TOC entry 4848 (class 2606 OID 49283)
-- Name: abonelik abonelik_basvuru_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.abonelik
    ADD CONSTRAINT abonelik_basvuru_id_fkey FOREIGN KEY (basvuru_id) REFERENCES public.abonelikbasvurusu(basvuru_id) ON DELETE CASCADE;


--
-- TOC entry 4849 (class 2606 OID 49288)
-- Name: abonelik abonelik_park_yeri_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.abonelik
    ADD CONSTRAINT abonelik_park_yeri_id_fkey FOREIGN KEY (park_yeri_id) REFERENCES public.parkyeri(park_yeri_id);


--
-- TOC entry 4843 (class 2606 OID 49251)
-- Name: abonelikbasvurusu abonelikbasvurusu_arac_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.abonelikbasvurusu
    ADD CONSTRAINT abonelikbasvurusu_arac_id_fkey FOREIGN KEY (arac_id) REFERENCES public.arac(arac_id) ON DELETE CASCADE;


--
-- TOC entry 4844 (class 2606 OID 49246)
-- Name: abonelikbasvurusu abonelikbasvurusu_musteri_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.abonelikbasvurusu
    ADD CONSTRAINT abonelikbasvurusu_musteri_id_fkey FOREIGN KEY (musteri_id) REFERENCES public.musteri(musteri_id) ON DELETE CASCADE;


--
-- TOC entry 4845 (class 2606 OID 49256)
-- Name: abonelikbasvurusu abonelikbasvurusu_paket_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.abonelikbasvurusu
    ADD CONSTRAINT abonelikbasvurusu_paket_id_fkey FOREIGN KEY (paket_id) REFERENCES public.abonelikpaketi(paket_id);


--
-- TOC entry 4846 (class 2606 OID 49261)
-- Name: abonelikbasvurusu abonelikbasvurusu_tercih_blok_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.abonelikbasvurusu
    ADD CONSTRAINT abonelikbasvurusu_tercih_blok_id_fkey FOREIGN KEY (tercih_blok_id) REFERENCES public.blok(blok_id) ON DELETE SET NULL;


--
-- TOC entry 4847 (class 2606 OID 49266)
-- Name: abonelikbasvurusu abonelikbasvurusu_yonetici_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.abonelikbasvurusu
    ADD CONSTRAINT abonelikbasvurusu_yonetici_id_fkey FOREIGN KEY (yonetici_id) REFERENCES public.otoparkyoneticisi(yonetici_id) ON DELETE SET NULL;


--
-- TOC entry 4842 (class 2606 OID 49216)
-- Name: arac arac_musteri_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.arac
    ADD CONSTRAINT arac_musteri_id_fkey FOREIGN KEY (musteri_id) REFERENCES public.musteri(musteri_id) ON DELETE CASCADE;


--
-- TOC entry 4840 (class 2606 OID 49182)
-- Name: blok blok_yonetici_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.blok
    ADD CONSTRAINT blok_yonetici_id_fkey FOREIGN KEY (yonetici_id) REFERENCES public.otoparkyoneticisi(yonetici_id) ON DELETE SET NULL;


--
-- TOC entry 4850 (class 2606 OID 49303)
-- Name: giriscikiskaydi giriscikiskaydi_arac_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.giriscikiskaydi
    ADD CONSTRAINT giriscikiskaydi_arac_id_fkey FOREIGN KEY (arac_id) REFERENCES public.arac(arac_id) ON DELETE SET NULL;


--
-- TOC entry 4851 (class 2606 OID 49318)
-- Name: giriscikiskaydi giriscikiskaydi_cikis_onaylayan_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.giriscikiskaydi
    ADD CONSTRAINT giriscikiskaydi_cikis_onaylayan_id_fkey FOREIGN KEY (cikis_onaylayan_id) REFERENCES public.otoparkyoneticisi(yonetici_id);


--
-- TOC entry 4852 (class 2606 OID 49313)
-- Name: giriscikiskaydi giriscikiskaydi_giris_onaylayan_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.giriscikiskaydi
    ADD CONSTRAINT giriscikiskaydi_giris_onaylayan_id_fkey FOREIGN KEY (giris_onaylayan_id) REFERENCES public.otoparkyoneticisi(yonetici_id);


--
-- TOC entry 4853 (class 2606 OID 49308)
-- Name: giriscikiskaydi giriscikiskaydi_park_yeri_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.giriscikiskaydi
    ADD CONSTRAINT giriscikiskaydi_park_yeri_id_fkey FOREIGN KEY (park_yeri_id) REFERENCES public.parkyeri(park_yeri_id);


--
-- TOC entry 4841 (class 2606 OID 49200)
-- Name: parkyeri parkyeri_blok_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.parkyeri
    ADD CONSTRAINT parkyeri_blok_id_fkey FOREIGN KEY (blok_id) REFERENCES public.blok(blok_id) ON DELETE CASCADE;


-- Completed on 2026-12-26 15:18:34

--
-- PostgreSQL database dump complete
--

\unrestrict N5IrLjGvEBbdvfZIXApmg7QM0VQCCalbE7xAPmOcV4iaBCYEl6GjlqEqQULHctX

