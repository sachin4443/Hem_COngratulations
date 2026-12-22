-- =============================================================================
-- OPTIONAL, run once by hand: copy the Congratulations data from the old
-- HemFoundation database into this Hem_Congratulation database.
--
-- 1. Run the app once first (it creates the tables).
-- 2. Open this file in pgAdmin on the Hem_Congratulation database.
-- 3. Change the line "src text := ..." below to the OLD HemFoundation
--    database and run the whole file.
--
-- Only reads the old database; nothing there is changed or deleted.
-- Copies only when the new tables are still empty (safe to run again).
-- Then copy the photo folder:  <HemFoundation>/App_Data/Congratulations/*
--                         to:  <HemCongratulations>/App_Data/Congratulations/
-- =============================================================================

CREATE EXTENSION IF NOT EXISTS dblink;

DO $$
DECLARE
    -- the OLD database (change host / name / user / password)
    src text := 'host=localhost port=5432 dbname=HemFoundation user=postgres password=CHANGE_ME';
BEGIN
    IF EXISTS (SELECT 1 FROM public.congratulation_contacts) OR EXISTS (SELECT 1 FROM public.congratulation_wishes) THEN
        RAISE NOTICE 'Skipped: the new tables already have data.';
        RETURN;
    END IF;

    INSERT INTO public.congratulation_contacts
        (id, full_name, occasion, occasion_day, occasion_month, occasion_year, mobile, notes,
         email, address, city, pincode, is_active, created_at, created_by, updated_at)
    SELECT * FROM dblink(src, '
        SELECT id, full_name, occasion, occasion_day, occasion_month, occasion_year, mobile, notes,
               email, address, city, pincode, is_active, created_at, created_by, updated_at
        FROM public.congratulation_contacts')
    AS t(id int, full_name text, occasion text, occasion_day smallint, occasion_month smallint, occasion_year smallint,
         mobile text, notes text, email text, address text, city text, pincode text, is_active boolean,
         created_at timestamp, created_by text, updated_at timestamp);

    INSERT INTO public.congratulation_wishes
        (id, contact_id, name_on_card, occasion, wish_date, status, generated_at, generated_by,
         photo_path, delivered_at, delivered_by, prasad_delivered_on, prasad_saved_by)
    SELECT * FROM dblink(src, '
        SELECT id, contact_id, name_on_card, occasion, wish_date, status, generated_at, generated_by,
               photo_path, delivered_at, delivered_by, prasad_delivered_on, prasad_saved_by
        FROM public.congratulation_wishes')
    AS t(id int, contact_id int, name_on_card text, occasion text, wish_date date, status text,
         generated_at timestamp, generated_by text, photo_path text, delivered_at timestamp, delivered_by text,
         prasad_delivered_on date, prasad_saved_by text);

    PERFORM setval(pg_get_serial_sequence('public.congratulation_contacts', 'id'), COALESCE((SELECT max(id) FROM public.congratulation_contacts), 0) + 1, false);
    PERFORM setval(pg_get_serial_sequence('public.congratulation_wishes', 'id'), COALESCE((SELECT max(id) FROM public.congratulation_wishes), 0) + 1, false);

    RAISE NOTICE 'Copied % contacts and % cards.',
        (SELECT count(*) FROM public.congratulation_contacts), (SELECT count(*) FROM public.congratulation_wishes);
END $$;
