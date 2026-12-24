-- Marriage Arranger database schema (PostgreSQL)
--
-- GENERATED FROM THE EF CORE MIGRATIONS - DO NOT EDIT BY HAND.
-- To change the schema: change the model, add a migration (see README), then run scripts/generate-schema-sql.sh
--
-- The script is idempotent: on an empty database it creates everything, on an existing one it applies only the
-- migrations that are missing. Apply it with:
--   psql -d ArrangeMarriageDb -f docs/database_schema.sql

CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    migration_id character varying(150) NOT NULL,
    product_version character varying(32) NOT NULL,
    CONSTRAINT pk___ef_migrations_history PRIMARY KEY (migration_id)
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE TABLE membership_packages (
        package_id uuid NOT NULL,
        name character varying(50) NOT NULL,
        description text,
        price numeric(10,2) NOT NULL,
        duration_days integer NOT NULL,
        features jsonb,
        created_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_membership_packages PRIMARY KEY (package_id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE TABLE users (
        user_id uuid NOT NULL,
        username character varying(50) NOT NULL,
        password_hash text NOT NULL,
        email character varying(100) NOT NULL,
        phone_number character varying(20) NOT NULL,
        role character varying(32) NOT NULL,
        is_verified boolean NOT NULL,
        created_at timestamp with time zone NOT NULL,
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_users PRIMARY KEY (user_id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE TABLE documents (
        document_id uuid NOT NULL,
        user_id uuid NOT NULL,
        document_type character varying(50) NOT NULL,
        file_url text NOT NULL,
        is_verified boolean NOT NULL,
        verified_at timestamp with time zone,
        uploaded_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_documents PRIMARY KEY (document_id),
        CONSTRAINT fk_documents_users_user_id FOREIGN KEY (user_id) REFERENCES users (user_id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE TABLE messages (
        message_id uuid NOT NULL,
        sender_id uuid NOT NULL,
        receiver_id uuid NOT NULL,
        content text NOT NULL,
        is_read boolean NOT NULL,
        created_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_messages PRIMARY KEY (message_id),
        CONSTRAINT fk_messages_users_receiver_id FOREIGN KEY (receiver_id) REFERENCES users (user_id) ON DELETE RESTRICT,
        CONSTRAINT fk_messages_users_sender_id FOREIGN KEY (sender_id) REFERENCES users (user_id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE TABLE payments (
        payment_id uuid NOT NULL,
        user_id uuid NOT NULL,
        amount numeric(15,2) NOT NULL,
        payment_type character varying(32) NOT NULL,
        status character varying(32) NOT NULL,
        transaction_id character varying(100),
        fee_type character varying(50),
        payment_date timestamp with time zone,
        created_at timestamp with time zone NOT NULL,
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_payments PRIMARY KEY (payment_id),
        CONSTRAINT fk_payments_users_user_id FOREIGN KEY (user_id) REFERENCES users (user_id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE TABLE profiles (
        profile_id uuid NOT NULL,
        user_id uuid NOT NULL,
        full_name character varying(100) NOT NULL,
        gender character varying(10) NOT NULL,
        dob date NOT NULL,
        height_cm integer,
        weight_kg integer,
        religion character varying(50),
        caste_community character varying(50),
        mother_tongue character varying(50),
        marital_status character varying(32) NOT NULL,
        education character varying(100),
        occupation character varying(100),
        annual_income numeric(15,2),
        address text,
        city character varying(50),
        state character varying(50),
        country character varying(50),
        smoking boolean NOT NULL,
        drinking boolean NOT NULL,
        diet character varying(20),
        hobbies text,
        created_at timestamp with time zone NOT NULL,
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_profiles PRIMARY KEY (profile_id),
        CONSTRAINT fk_profiles_users_user_id FOREIGN KEY (user_id) REFERENCES users (user_id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE TABLE proposals (
        proposal_id uuid NOT NULL,
        sender_id uuid NOT NULL,
        receiver_id uuid NOT NULL,
        status character varying(32) NOT NULL,
        match_score integer,
        notes text,
        created_at timestamp with time zone NOT NULL,
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_proposals PRIMARY KEY (proposal_id),
        CONSTRAINT fk_proposals_users_receiver_id FOREIGN KEY (receiver_id) REFERENCES users (user_id) ON DELETE CASCADE,
        CONSTRAINT fk_proposals_users_sender_id FOREIGN KEY (sender_id) REFERENCES users (user_id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE TABLE subscriptions (
        subscription_id uuid NOT NULL,
        user_id uuid NOT NULL,
        package_id uuid NOT NULL,
        start_date date NOT NULL,
        end_date date NOT NULL,
        payment_status character varying(20) NOT NULL,
        created_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_subscriptions PRIMARY KEY (subscription_id),
        CONSTRAINT fk_subscriptions_membership_packages_package_id FOREIGN KEY (package_id) REFERENCES membership_packages (package_id) ON DELETE CASCADE,
        CONSTRAINT fk_subscriptions_users_user_id FOREIGN KEY (user_id) REFERENCES users (user_id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE TABLE family_details (
        family_detail_id uuid NOT NULL,
        profile_id uuid NOT NULL,
        father_name character varying(100),
        mother_name character varying(100),
        siblings_count integer,
        family_type character varying(50),
        family_business text,
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_family_details PRIMARY KEY (family_detail_id),
        CONSTRAINT fk_family_details_profiles_profile_id FOREIGN KEY (profile_id) REFERENCES profiles (profile_id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE TABLE partner_preferences (
        preference_id uuid NOT NULL,
        profile_id uuid NOT NULL,
        min_age integer,
        max_age integer,
        min_height_cm integer,
        max_height_cm integer,
        preferred_education character varying(100),
        preferred_religion character varying(50),
        preferred_caste character varying(50),
        preferred_location character varying(100),
        min_income numeric(15,2),
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_partner_preferences PRIMARY KEY (preference_id),
        CONSTRAINT fk_partner_preferences_profiles_profile_id FOREIGN KEY (profile_id) REFERENCES profiles (profile_id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE TABLE marriage_successes (
        success_id uuid NOT NULL,
        bride_id uuid NOT NULL,
        groom_id uuid NOT NULL,
        proposal_id uuid NOT NULL,
        engagement_date date,
        marriage_date date,
        success_fee_amount numeric(15,2),
        success_fee_status character varying(32) NOT NULL,
        created_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_marriage_successes PRIMARY KEY (success_id),
        CONSTRAINT fk_marriage_successes_proposals_proposal_id FOREIGN KEY (proposal_id) REFERENCES proposals (proposal_id) ON DELETE CASCADE,
        CONSTRAINT fk_marriage_successes_users_bride_id FOREIGN KEY (bride_id) REFERENCES users (user_id) ON DELETE CASCADE,
        CONSTRAINT fk_marriage_successes_users_groom_id FOREIGN KEY (groom_id) REFERENCES users (user_id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE TABLE meetings (
        meeting_id uuid NOT NULL,
        proposal_id uuid NOT NULL,
        meeting_date timestamp with time zone NOT NULL,
        venue text,
        is_online boolean NOT NULL,
        status character varying(32) NOT NULL,
        created_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_meetings PRIMARY KEY (meeting_id),
        CONSTRAINT fk_meetings_proposals_proposal_id FOREIGN KEY (proposal_id) REFERENCES proposals (proposal_id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE TABLE meeting_feedback (
        feedback_id uuid NOT NULL,
        meeting_id uuid NOT NULL,
        user_id uuid NOT NULL,
        rating integer NOT NULL,
        comments text,
        created_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_meeting_feedback PRIMARY KEY (feedback_id),
        CONSTRAINT ck_meeting_feedback_rating CHECK (rating >= 1 AND rating <= 5),
        CONSTRAINT fk_meeting_feedback_meetings_meeting_id FOREIGN KEY (meeting_id) REFERENCES meetings (meeting_id) ON DELETE CASCADE,
        CONSTRAINT fk_meeting_feedback_users_user_id FOREIGN KEY (user_id) REFERENCES users (user_id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE INDEX ix_documents_user_id ON documents (user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_family_details_profile_id ON family_details (profile_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE INDEX ix_marriage_successes_bride_id ON marriage_successes (bride_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE INDEX ix_marriage_successes_groom_id ON marriage_successes (groom_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE INDEX ix_marriage_successes_proposal_id ON marriage_successes (proposal_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_meeting_feedback_meeting_id_user_id ON meeting_feedback (meeting_id, user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE INDEX ix_meeting_feedback_user_id ON meeting_feedback (user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE INDEX ix_meetings_proposal_id ON meetings (proposal_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE INDEX ix_messages_receiver_id ON messages (receiver_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE INDEX ix_messages_sender_id_receiver_id ON messages (sender_id, receiver_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_partner_preferences_profile_id ON partner_preferences (profile_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE INDEX ix_payments_user_id ON payments (user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE INDEX ix_profiles_caste_community ON profiles (caste_community);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE INDEX ix_profiles_gender ON profiles (gender);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE INDEX ix_profiles_religion ON profiles (religion);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_profiles_user_id ON profiles (user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE INDEX ix_proposals_receiver_id ON proposals (receiver_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE INDEX ix_proposals_sender_id ON proposals (sender_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE INDEX ix_proposals_status ON proposals (status);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE INDEX ix_subscriptions_package_id ON subscriptions (package_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE INDEX ix_subscriptions_user_id ON subscriptions (user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_users_email ON users (email);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_users_phone_number ON users (phone_number);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_users_username ON users (username);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261224101628_InitialCreate') THEN
    INSERT INTO "__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20261224101628_InitialCreate', '10.0.9');
    END IF;
END $EF$;
COMMIT;

