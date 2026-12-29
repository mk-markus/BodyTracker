using System.Web;

namespace BodyTracker.Services
{
    public class SqlCommandProvider
    {
        #region Standard SQL Commands

        /// <summary>
        /// Generates the SQL command string for inserting a new person record into the database.
        /// </summary>
        /// <remarks>Constructs an INSERT statement for the <c>tbl_Persons</c> table using parameterized values for first name, last name, date of birth, and height, followed by a SELECT statement to retrieve the last inserted identifier.</remarks>
        /// <returns>A string containing the parameterized SQL insert query and ID selection command.</returns>
        public string GetNewPersonCreateSql()
        {
            return "INSERT INTO tbl_Persons (person_first_name, person_last_name, person_birth_date, person_height) VALUES (@v, @n, @g, @k); SELECT LAST_INSERT_ID();";
        }

        /// <summary>
        /// Generates the SQL script to create the core application database tables if they do not already exist.
        /// </summary>
        /// <remarks>Creates the <c>tbl_Persons</c>, <c>tbl_BodyMetrics</c> (with unique constraints and foreign key relationships), and <c>tbl_BodyDimensions</c> tables for storing personal information, body metrics, and circumference or skinfold measurements.</remarks>
        /// <returns>A string containing the complete multi-table creation SQL script.</returns>
        public string CmdCreateTableIfNotExist()
        {
            return @"CREATE TABLE IF NOT EXISTS tbl_Persons (  ID INT AUTO_INCREMENT PRIMARY KEY,
                                                                person_first_name VARCHAR(50),
                                                                person_last_name VARCHAR(50),
                                                                person_birth_date DATE
                                                            );
                                                            CREATE TABLE IF NOT EXISTS tbl_BodyMetrics (
	                                                            MetrikID INT(11) NOT NULL AUTO_INCREMENT,
	                                                            PersonID_FK INT(11) NOT NULL,
	                                                            create_at DATETIME NULL DEFAULT current_timestamp(),
	                                                            Gewicht_kg DECIMAL(7,2) NULL DEFAULT NULL,
	                                                            BMI DECIMAL(7,2) NULL DEFAULT NULL,
	                                                            Koerperfett_Prozent DECIMAL(7,2) NULL DEFAULT NULL,
	                                                            Körperfett_oben_Prozent DECIMAL(7,2) NULL DEFAULT NULL,
	                                                            Körperfett_unten_Prozent DECIMAL(7,2) NULL DEFAULT NULL,
	                                                            Muskelmasse_Prozent DECIMAL(7,2) NULL DEFAULT NULL,
	                                                            Muskelmasse_oben_Prozent DECIMAL(7,2) NULL DEFAULT NULL,
	                                                            Muskelmasse_unten_Prozent DECIMAL(7,2) NULL DEFAULT NULL,
	                                                            Körperknochen_Masse DECIMAL(7,2) NULL DEFAULT NULL,
	                                                            Körperwasser_Prozent DECIMAL(7,2) NULL DEFAULT NULL,
	                                                            Viszeralfett INT(11) NULL DEFAULT NULL,
	                                                            PRIMARY KEY (MetrikID) USING BTREE,
	                                                            UNIQUE INDEX UQ_Metrik_Person_Datum (PersonID_FK, create_at) USING BTREE,
	                                                            CONSTRAINT FK_PersonMetrik FOREIGN KEY (PersonID_FK) REFERENCES tbl_Persons (ID) ON UPDATE RESTRICT ON DELETE CASCADE
                                                            );
                                                            CREATE TABLE IF NOT EXISTS tbl_BodyDimensions (
                                                                AbmessungID INT AUTO_INCREMENT PRIMARY KEY,
                                                                PersonID_FK INT NOT NULL,
                                                                create_at DATETIME DEFAULT CURRENT_TIMESTAMP,
                                                                Brustumfang_cm DECIMAL(7,2),
                                                                Bauchumfang_cm DECIMAL(7,2),
                                                                Hueftumfang_cm DECIMAL(7,2),
                                                                Brustfalte_mm DECIMAL(7,2),
                                                                Achselfalte_mm DECIMAL(7,2),
                                                                Bauchfalte_mm DECIMAL(7,2),
                                                                Hüftfalte_mm DECIMAL(7,2),
                                                                Oberschenkelfalte_mm DECIMAL(7,2),
                                                                Rückenfalte_mm DECIMAL(7,2),
                                                                Trizepsfalte_mm DECIMAL(7,2),
                                                                CONSTRAINT FK_PersonAbmessung FOREIGN KEY (PersonID_FK) REFERENCES tbl_Persons (ID) ON DELETE CASCADE
                                                            );";
        }

        /// <summary>
        /// Generates the SQL query string to count the total number of person records stored in the database.
        /// </summary>
        /// <remarks>Constructs a <c>SELECT COUNT(*)</c> statement targeting the <c>tbl_Persons</c> table.</remarks>
        /// <returns>A string containing the SQL count query.</returns>
        public string GetPersonCountSql()
        {
            return "SELECT COUNT(*) FROM tbl_Persons";
        }

        #endregion

        #region Person Measurement / Dimension / Metric SQL Commands

        /// <summary>
        /// Generates the SQL command string for deleting a person's body bodyMeasurement or dimension record by its unique identifier.
        /// </summary>
        /// <remarks>Constructs a parameterized DELETE statement targeting the <c>tbl_BodyDimensions</c> table.</remarks>
        /// <returns>A string containing the parameterized SQL delete query for body dimensions.</returns>
        public string GetPersonDimensionDeleteSql()
        {
            return "DELETE FROM tbl_BodyDimensions WHERE dimension_id=@id";
        }

        /// <summary>
        /// Generates the SQL command string for deleting a person's body metric record by its unique identifier.
        /// </summary>
        /// <remarks>Constructs a parameterized DELETE statement targeting the <c>tbl_BodyMetrics</c> table.</remarks>
        /// <returns>A string containing the parameterized SQL delete query for body metrics.</returns>
        public string GetPersonMetricDeleteSql()
        {
            return "DELETE FROM tbl_BodyMetrics WHERE metric_id=@id";
        }

        /// <summary>
        /// Generates the SQL query string to retrieve the most recent body dimension or circumference record for a specific person up to a given date.
        /// </summary>
        /// <remarks>Constructs a SELECT statement targeting the <c>tbl_BodyDimensions</c> table, filtering by person ID and date boundary, ordered descending by bodyMeasurement date with a limit of one.</remarks>
        /// <returns>A string containing the parameterized SQL query for retrieving the last person dimension record.</returns>
        public string GetLastPersonDimensionsSql()
        {
            return @"SELECT
                dimension_id,
                person_id,
                create_at,
                chest_circumference_current,
                abdomen_circumference_current,
                hip_circumference_current,
                chest_skin_fold_current,
                axilla_skin_fold_current,
                abdomen_skin_fold_current,
                hip_skin_fold_current,
                thigh_skin_fold_current,
                back_skin_fold_current,
                tricep_skin_fold_current
            FROM tbl_BodyDimensions
            WHERE person_id = @pid
              AND DATE(create_at) <= @today
            ORDER BY create_at DESC
            LIMIT 1";
        }

        /// <summary>
        /// Generates the SQL query string to retrieve the most recent body metric record for a specific person up to a given date.
        /// </summary>
        /// <remarks>Constructs a SELECT statement targeting the <c>tbl_BodyMetrics</c> table, filtering by person ID and date boundary, ordered descending by bodyMeasurement date with a limit of one.</remarks>
        /// <returns>A string containing the parameterized SQL query for retrieving the last person metric record.</returns>
        public string GetLastPersonMetricsSql()
        {
            return @"SELECT
                metric_id,
                person_id,
                create_at,
                weight_current,
                bmi_current,
                body_fat_percentage_current,
                upper_body_fat_percentage_current,
                lower_body_fat_percentage_current,
                muscle_mass_percentage_current,
                upper_body_muscle_mass_percentage_current,
                lower_body_muscle_mass_percentage_current,
                bone_mass_current,
                body_water_percentage_current,
                visceral_fat_current
            FROM tbl_BodyMetrics
            WHERE person_id = @pid
              AND DATE(create_at) <= @today
            ORDER BY create_at DESC
            LIMIT 1";
        }

        /// <summary>
        /// Generates the SQL query string to retrieve the most recent body metric record for a specific person up to a given date.
        /// </summary>
        /// <remarks>Constructs a SELECT statement targeting the <c>tbl_BodyMetrics</c> table, filtering by person ID and date boundary, ordered descending by bodyMeasurement date with a limit of one.</remarks>
        /// <returns>A string containing the parameterized SQL query for retrieving the last person metric record.</returns>
        public string GetLastPersonMetricsForAISql()
        {
            return @"SELECT
                        metric_id,
                        person_id,
                        create_at,
                        weight_current,
                        bmi_current,
                        body_fat_percentage_current,
                        upper_body_fat_percentage_current,
                        lower_body_fat_percentage_current,
                        muscle_mass_percentage_current,
                        upper_body_muscle_mass_percentage_current,
                        lower_body_muscle_mass_percentage_current,
                        bone_mass_current,
                        body_water_percentage_current,
                        visceral_fat_current
                    FROM tbl_BodyMetrics
                    WHERE person_id = 1
                      AND create_at >= @start
                      AND create_at < @end
                    ORDER BY create_at DESC";
        }

        /// <summary>
        /// Generates the SQL query string to retrieve combined body metrics and dimensions joined by bodyMeasurement date for a specific person.
        /// </summary>
        /// <remarks>Constructs a SELECT statement with a LEFT JOIN between <c>tbl_BodyMetrics</c> and <c>tbl_BodyDimensions</c> based on 
        /// matching dates and person IDs, ordered ascending by bodyMeasurement date.</remarks>
        /// <returns>A string containing the parameterized SQL join query for complete current measurements.</returns>
        public string GetPersonMeasurementsSql()
        {
            return @"SELECT
                m.metric_id,
                a.dimension_id,
                m.create_at,
                m.weight_current,
                m.bmi_current,
                m.body_fat_percentage_current,
                m.upper_body_fat_percentage_current,
                m.lower_body_fat_percentage_current,
                m.muscle_mass_percentage_current,
                m.upper_body_muscle_mass_percentage_current,
                m.lower_body_muscle_mass_percentage_current,
                m.bone_mass_current,
                m.body_water_percentage_current,
                m.visceral_fat_current,

                a.chest_circumference_current,
                a.abdomen_circumference_current,
                a.hip_circumference_current,
                a.chest_skin_fold_current,
                a.axilla_skin_fold_current,
                a.abdomen_skin_fold_current,
                a.hip_skin_fold_current,
                a.thigh_skin_fold_current,
                a.back_skin_fold_current,
                a.tricep_skin_fold_current

            FROM tbl_BodyMetrics m
            LEFT JOIN tbl_BodyDimensions a
                ON DATE(m.create_at) = DATE(a.create_at)
                AND a.person_id = m.person_id
            WHERE m.person_id = @pid
            ORDER BY m.create_at";
        }

        /// <summary>
        /// Generates the SQL query string to retrieve initial baseline body composition and dimension measurements for a person.
        /// </summary>
        /// <remarks>Constructs a SELECT statement joining the <c>tbl_BodyMetrics</c> and <c>tbl_BodyDimensions</c> tables by person ID and 
        /// matching creation dates, ordered chronologically.</remarks>
        /// <returns>A string containing the SQL query for initial person measurements.</returns>
        public string GetInitialPersonMeasurementsSql()
        {
            return @"SELECT
                m.metric_id,
                a.dimension_id,
                m.create_at,

                m.weight_initial,
                m.bmi_initial,
                m.body_fat_percentage_initial,
                m.upper_body_fat_percentage_initial,
                m.lower_body_fat_percentage_initial,
                m.muscle_mass_percentage_initial,
                m.upper_body_muscle_mass_percentage_initial,
                m.lower_body_muscle_mass_percentage_initial,
                m.bone_mass_initial,
                m.body_water_percentage_initial,
                m.visceral_fat_initial,

                a.chest_circumference_initial,
                a.abdomen_circumference_initial,
                a.hip_circumference_initial,
                a.chest_skin_fold_initial,
                a.axilla_skin_fold_initial,
                a.abdomen_skin_fold_initial,
                a.hip_skin_fold_initial,
                a.thigh_skin_fold_initial,
                a.back_skin_fold_initial,
                a.tricep_skin_fold_initial

            FROM tbl_BodyMetrics m
            LEFT JOIN tbl_BodyDimensions a
                ON DATE(m.create_at) = DATE(a.create_at)
                AND a.person_id = m.person_id
            WHERE m.person_id = @pid
            ORDER BY m.create_at";
        }

        /// <summary>
        /// Generates the SQL query string to retrieve all person records ordered alphabetically by last name and first name.
        /// </summary>
        /// <remarks>Constructs a SELECT statement targeting the <c>tbl_Persons</c> table.</remarks>
        /// <returns>A string containing the SQL query to fetch all persons.</returns>
        public string GetPersonExistenceCheckSql()
        {
            return "SELECT person_id, person_first_name, person_last_name, person_birth_date, person_height FROM tbl_Persons ORDER BY person_last_name, person_first_name";
        }

        /// <summary>
        /// Generates the SQL command string for inserting a new body dimension or circumference record into the database.
        /// </summary>
        /// <remarks>Constructs an INSERT statement targeting the <c>tbl_BodyDimensions</c> table using parameterized values for circumferences and skinfold measurements.</remarks>
        /// <returns>A string containing the parameterized SQL insert query for person dimensions.</returns>
        public string GetPersonDimensionInsertSql()
        {
            return @"INSERT INTO tbl_BodyDimensions(
                person_id,
                create_at,
                update_at,

                chest_circumference_current,
                chest_circumference_initial,

                abdomen_circumference_current,
                abdomen_circumference_initial,

                hip_circumference_current,
                hip_circumference_initial,

                chest_skin_fold_current,
                chest_skin_fold_initial,

                axilla_skin_fold_current,
                axilla_skin_fold_initial,

                abdomen_skin_fold_current,
                abdomen_skin_fold_initial,

                hip_skin_fold_current,
                hip_skin_fold_initial,

                thigh_skin_fold_current,
                thigh_skin_fold_initial,

                back_skin_fold_current,
                back_skin_fold_initial,

                tricep_skin_fold_current,
                tricep_skin_fold_initial
            )
            VALUES(
                @pid,
                @dt,
                @dt,

                @br,@br,
                @ba,@ba,
                @hu,@hu,

                @fzbreast,@fzbreast,
                @fzarmpit,@fzarmpit,
                @fzabdomen,@fzabdomen,
                @fzhip,@fzhip,
                @fzthigh,@fzthigh,
                @fzback,@fzback,
                @fztricep,@fztricep
            )";
        }

        /// <summary>
        /// Generates the SQL command string for inserting a new body metric record into the database.
        /// </summary>
        /// <remarks>Constructs an INSERT statement targeting the <c>tbl_BodyMetrics</c> table using parameterized values for weight, BMI, body fat percentages, muscle mass, bone mass, body water, and visceral fat.</remarks>
        /// <returns>A string containing the parameterized SQL insert query for person metrics.</returns>
        public string GetPersonMetricInsertSql()
        {
            return @"INSERT INTO tbl_BodyMetrics(
                person_id,
                create_at,
                update_at,

                weight_current,
                weight_initial,

                bmi_current,
                bmi_initial,

                body_fat_percentage_current,
                body_fat_percentage_initial,

                upper_body_fat_percentage_current,
                upper_body_fat_percentage_initial,

                lower_body_fat_percentage_current,
                lower_body_fat_percentage_initial,

                muscle_mass_percentage_current,
                muscle_mass_percentage_initial,

                upper_body_muscle_mass_percentage_current,
                upper_body_muscle_mass_percentage_initial,

                lower_body_muscle_mass_percentage_current,
                lower_body_muscle_mass_percentage_initial,

                bone_mass_current,
                bone_mass_initial,

                body_water_percentage_current,
                body_water_percentage_initial,

                visceral_fat_current,
                visceral_fat_initial
            )
            VALUES(
                @pid,
                @dt,
                @dt,

                @gw,@gw,
                @bmi,@bmi,
                @kf,@kf,
                @kfo,@kfo,
                @kfu,@kfu,
                @mm,@mm,
                @mmo,@mmo,
                @mmu,@mmu,
                @kk,@kk,
                @kw,@kw,
                @vf,@vf
            )";
        }

        /// <summary>
        /// Generates the SQL command string for updating an existing person's body metric record in the database.
        /// </summary>
        /// <remarks>Constructs an UPDATE statement targeting the <c>tbl_BodyMetrics</c> table using parameterized values 
        /// for weight, BMI, body fat percentages, muscle mass, body water, bone mass, and visceral fat, filtered by metric ID.</remarks>
        /// <returns>A string containing the parameterized SQL update query for person metrics.</returns>
        public string GetPersonMetricUpdateSql()
        {
            return @"UPDATE tbl_BodyMetrics
                    SET
                        weight_current=@gw,
                        bmi_current=@bmi,
                        body_fat_percentage_current=@kf,
                        upper_body_fat_percentage_current=@kfo,
                        lower_body_fat_percentage_current=@kfu,
                        muscle_mass_percentage_current=@mm,
                        upper_body_muscle_mass_percentage_current=@mmo,
                        lower_body_muscle_mass_percentage_current=@mmu,
                        bone_mass_current=@kk,
                        body_water_percentage_current=@kw,
                        visceral_fat_current=@vf,
                        update_at=CURRENT_TIMESTAMP
                    WHERE metric_id=@mid";
        }

        /// <summary>
        /// Generates the SQL command string for updating an existing person's body dimension or circumference record in the database.
        /// </summary>
        /// <remarks>Constructs an UPDATE statement targeting the <c>tbl_BodyDimensions</c> table using parameterized values for 
        /// circumferences and skinfold measurements, filtered by dimension ID.</remarks>
        /// <returns>A string containing the parameterized SQL update query for person dimensions.</returns>
        public string GetPersonDimensionUpdateSql()
        {
            return @"UPDATE tbl_BodyDimensions
                    SET
                        chest_circumference_current=@br,
                        abdomen_circumference_current=@ba,
                        hip_circumference_current=@hu,

                        chest_skin_fold_current=@fzbreast,
                        axilla_skin_fold_current=@fzarmpit,
                        abdomen_skin_fold_current=@fzabdomen,
                        hip_skin_fold_current=@fzhip,
                        thigh_skin_fold_current=@fzthigh,
                        back_skin_fold_current=@fzback,
                        tricep_skin_fold_current=@fztricep,

                        update_at=CURRENT_TIMESTAMP
                    WHERE dimension_id=@aid";
        }

        /// <summary>
        /// Generates the SQL query string to check whether any body measurements exist for a specific person within a given date range.
        /// </summary>
        /// <remarks>Constructs a <c>SELECT COUNT(1)</c> statement targeting the <c>tbl_BodyMetrics</c> table, filtering by 
        /// person ID and a half-open date interval.</remarks>
        /// <returns>A string containing the parameterized SQL existence check query.</returns>
        public string GetPersonMeasurementsExistSql()
        {
            return @"SELECT COUNT(1) FROM tbl_BodyMetrics WHERE person_id = @pid AND create_at >= @start AND create_at < @end";
        }

        /// <summary>
        /// Generates the SQL command string for updating an existing person's details in the database.
        /// </summary>
        /// <remarks>Constructs an UPDATE statement targeting the <c>tbl_Persons</c> table using parameterized values for first name, last name, date of birth, and height, filtered by person ID.</remarks>
        /// <returns>A string containing the parameterized SQL update query for person details.</returns>
        public string GetPersonUpdateSql()
        {
            return "UPDATE tbl_Persons SET person_first_name=@v, person_last_name=@n, person_birth_date=@g, person_height=@k WHERE person_id=@pid";
        }

        #endregion

        #region Samsung Health Heart Rate SQL Command

        /// <summary>
        /// Generates the SQL statement (Upsert) to insert or update Samsung Health heart rate records in the tbl_HeartRate table.
        /// </summary>
        /// <returns>An SQL string containing an INSERT...ON DUPLICATE KEY UPDATE command.</returns>
        public string GetSamsungHeartRateUpsertSql()
        {
            return @"INSERT INTO tbl_HeartRate
        (
            person_id,
            source,
            tag_id,
            createShVer,

            start_time,
            end_time,
            update_time,
            create_time,
            time_offset,

            custom,
            binning_data,
            modify_shver,
            client_data_id,

            heart_rate,
            heart_rate_max,
            heart_rate_min,
            heart_beat_count,

            client_dataver,

            comment,
            package_name,

            device_uuid,
            data_uuid
        )
        VALUES
        (
            @PersonId,

            @Source,
            @TagId,
            @CreateShVer,

            @StartTime,
            @EndTime,
            @UpdateTime,
            @CreateTime,
            @TimeOffset,

            @Custom,
            @BinningData,
            @ModifyShVer,
            @ClientDataId,

            @HeartRate,
            @HeartRateMax,
            @HeartRateMin,
            @HeartBeatCount,

            @ClientDataVer,

            @Comment,
            @PackageName,

            @DeviceUuid,
            @DataUuid
        )
        ON DUPLICATE KEY UPDATE

            source           = VALUES(source),
            tag_id           = VALUES(tag_id),
            createShVer      = VALUES(createShVer),

            start_time       = VALUES(start_time),
            end_time         = VALUES(end_time),
            update_time      = VALUES(update_time),
            create_time      = VALUES(create_time),
            time_offset      = VALUES(time_offset),

            custom           = VALUES(custom),
            binning_data     = VALUES(binning_data),
            modify_shver     = VALUES(modify_shver),
            client_data_id   = VALUES(client_data_id),

            heart_rate       = VALUES(heart_rate),
            heart_rate_max   = VALUES(heart_rate_max),
            heart_rate_min   = VALUES(heart_rate_min),
            heart_beat_count = VALUES(heart_beat_count),

            client_dataver   = VALUES(client_dataver),

            comment          = VALUES(comment),
            package_name     = VALUES(package_name),
            device_uuid      = VALUES(device_uuid),
            data_uuid        = VALUES(data_uuid);";
        }

        /// <summary>
        /// Generates the SQL command string for updating existing heart rate records in the database.
        /// </summary>
        /// <remarks>Constructs an UPDATE statement targeting the <c>tbl_HeartRate</c> table using parameterized metrics and metadata, filtered by data UUID.</remarks>
        /// <returns>A string containing the parameterized SQL update query for heart rates.</returns>
        public string GetHeartRateUpdateSql()
        {
            return @"UPDATE tbl_HeartRate
                    SET
                        source = @Source,
                        tag_id = @TagId,
                        createShVer = @CreateShVer,
                        start_time = @StartTime,
                        end_time = @EndTime,
                        update_time = @UpdateTime,
                        create_time = @CreateTime,
                        time_offset = @TimeOffset,
                        custom = @Custom,
                        binning_data = @BinningData,
                        modify_shver = @ModifyShVer,
                        client_data_id = @ClientDataId,
                        heart_rate = @HeartRate,
                        heart_rate_max = @HeartRateMax,
                        heart_rate_min = @HeartRateMin,
                        heart_beat_count = @HeartBeatCount,
                        client_dataver = @ClientDataVer,
                        comment = @Comment,
                        package_name = @PackageName,
                        device_uuid = @DeviceUuid
                    WHERE data_uuid = @DataUuid;";
        }

        /// <summary>
        /// Generates the SQL query string to retrieve existing heart rate identifiers for synchronization checks.
        /// </summary>
        /// <remarks>Constructs a SELECT statement targeting the <c>tbl_HeartRate</c> table to fetch data UUIDs and update timestamps for a specific person.</remarks>
        /// <returns>A string containing the SQL query for existing heart rate checks.</returns>
        public string GetHeartRateExistenceCheckSql()
        {
            return @"SELECT
                heart_rate_id,
               data_uuid,
               update_time
               FROM tbl_HeartRate
               WHERE person_id = @PersonId;";
        }

        /// <summary>
        /// Generates the SQL statement to retrieve Samsung Health heart rate records from the database, ordered by start time descending.
        /// </summary>
        /// <returns>A SQL select query string targeting the <c>tbl_HeartRate</c> table.</returns>
        public string GetSamsungHeartRateSql()
        {
            return @"
                    SELECT
                    heart_rate_id,
                    source,
                    tag_id,
                    createShVer,
                    start_time,
                    end_time,
                    update_time,
                    create_time,
                    time_offset,
                    custom,
                    binning_data,
                    modify_shver,
                    client_data_id,
                    heart_rate,
                    heart_rate_max,
                    heart_rate_min,
                    heart_beat_count,
                    client_dataver,
                    device_uuid,
                    comment,
                    package_name,
                    data_uuid
                FROM tbl_HeartRate
                WHERE person_id = @PersonID
                ORDER BY start_time DESC;";
        }

        /// <summary>
        /// Generates the SQL query string used to retrieve essential heart rate dashboard metrics for a specific person, ordered by create time ascending.
        /// </summary>
        /// <returns>A SQL select query string targeting the <c>tbl_HeartRate</c> table for dashboard aggregation.</returns>
        public string GetSamsungHeartRateDashboardSql()
        {
            return @"SELECT
                create_time,
                heart_rate,
                heart_rate_max,                    
                heart_rate_min
            FROM tbl_HeartRate
            WHERE person_id = @PersonId
            ORDER BY create_time;";
        }

        /// <summary>
        /// Retrieves the SQL command string used to delete a specific heart rate record from the database by its unique identifier.
        /// </summary>
        /// <returns>A SQL delete command string targeting the <c>tbl_HeartRate</c> table.</returns>
        public string GetSamsungHeartRateDeleteSql()
        {
            return @"DELETE FROM tbl_HeartRate WHERE heart_rate_id = @id";
        }

        #endregion

        #region Samsug Health Oxygen Saturation SQL Command

        /// <summary>
        /// Generates the SQL statement (Upsert) to insert or update Samsung Health oxygen saturation records in the tbl_OxygenSaturation table.
        /// </summary>
        /// <returns>An SQL string containing an INSERT...ON DUPLICATE KEY UPDATE command.</returns>
        public string GetSamsungOxygenSaturationUpsertSql()
        {
            return @"INSERT INTO tbl_OxygenSaturation
            (
                person_id,

                integrated_id,
                client_data_id,
                tag_id,

                start_time,
                end_time,
                update_time,
                create_time,

                time_offset,

                custom,

                spo2,
                spo2_max,
                spo2_min,

                low_spo2duration,
                coverage_rate,

                heart_rate,

                comment,

                data_uuid,
                device_uuid,

                package_name,

                createShVer,
                modify_shver,
                client_dataver,

                source,
                binning_data
            )
            VALUES
            (
                @PersonId,

                @IntegratedId,
                @ClientDataId,
                @TagId,

                @StartTime,
                @EndTime,
                @UpdateTime,
                @CreateTime,

                @TimeOffset,

                @Custom,

                @Spo2,
                @Spo2Max,
                @Spo2Min,

                @LowSpo2Duration,
                @CoverageRate,

                @HeartRate,

                @Comment,

                @DataUuid,
                @DeviceUuid,

                @PackageName,

                @CreateShVer,
                @ModifyShVer,
                @ClientDataVer,

                @Source,
                @BinningData
            )
            ON DUPLICATE KEY UPDATE

                person_id       = VALUES(person_id),

                integrated_id   = VALUES(integrated_id),
                client_data_id  = VALUES(client_data_id),
                tag_id          = VALUES(tag_id),

                start_time      = VALUES(start_time),
                end_time        = VALUES(end_time),
                create_time     = VALUES(create_time),

                time_offset     = VALUES(time_offset),

                custom          = VALUES(custom),

                spo2            = VALUES(spo2),
                spo2_max        = VALUES(spo2_max),
                spo2_min        = VALUES(spo2_min),

                low_spo2duration = VALUES(low_spo2duration),
                coverage_rate    = VALUES(coverage_rate),

                heart_rate      = VALUES(heart_rate),

                comment         = VALUES(comment),

                device_uuid     = VALUES(device_uuid),

                package_name    = VALUES(package_name),

                createShVer     = VALUES(createShVer),
                modify_shver    = VALUES(modify_shver),
                client_dataver  = VALUES(client_dataver),

                source          = VALUES(source),
                binning_data    = VALUES(binning_data),

                update_time     = CURRENT_TIMESTAMP;";
        }

        /// <summary>
        /// Generates the SQL query string to retrieve existing Samsung Health oxygen saturation identifiers for synchronization checks.
        /// </summary>
        /// <remarks>Constructs a SELECT statement targeting the <c>tbl_OxygenSaturation</c> table to fetch data UUIDs
        /// and update timestamps for a specific person.</remarks>
        /// <returns>A string containing the SQL query for existing oxygen saturation checks.</returns>
        public string GetSamsungOxygenSaturationExistenceCheckSql()
        {
            return @"SELECT
                      oxygen_saturation_id,
                     data_uuid,
                     update_time
                     FROM tbl_OxygenSaturation
                     WHERE person_id = @PersonId;";
        }

        /// <summary>
        /// Generates the SQL command string for updating existing Samsung Health oxygen saturation records in the database.
        /// </summary>
        /// <remarks>Constructs an UPDATE statement targeting the <c>tbl_OxygenSaturation</c> table using parameterized SpO2 metrics
        /// and device metadata, filtered by person ID and data UUID.</remarks>
        /// <returns>A string containing the parameterized SQL update query for oxygen saturation.</returns>
        public string GetSamsungOxygenSaturationUpdateSql()
        {
            return @"UPDATE tbl_OxygenSaturation
            SET
                integrated_id   = @IntegratedId,
                client_data_id  = @ClientDataId,
                tag_id          = @TagId,

                start_time      = @StartTime,
                end_time        = @EndTime,
                update_time     = CURRENT_TIMESTAMP,
                create_time     = @CreateTime,

                time_offset     = @TimeOffset,

                custom          = @Custom,

                spo2            = @Spo2,
                spo2_max        = @Spo2Max,
                spo2_min        = @Spo2Min,

                low_spo2duration = @LowSpo2Duration,
                coverage_rate    = @CoverageRate,

                heart_rate      = @HeartRate,

                comment         = @Comment,

                device_uuid     = @DeviceUuid,
                package_name    = @PackageName,

                createShVer     = @CreateShVer,
                modify_shver    = @ModifyShVer,
                client_dataver  = @ClientDataVer,

                source          = @Source,
                binning_data    = @BinningData

            WHERE
                person_id = @PersonId
                AND data_uuid = @DataUuid;";
        }

        /// <summary>
        /// Generates the SQL command string for updating existing Samsung Health oxygen saturation records in the database.
        /// </summary>
        /// <remarks>Constructs an UPDATE statement targeting the <c>tbl_OxygenSaturation</c> table using parameterized SpO2 metrics
        /// and device metadata, filtered by person ID and data UUID.</remarks>
        /// <returns>A string containing the parameterized SQL update query for oxygen saturation.</returns>
        public string GetSamsungOxygenSaturationSql()
        {
            return @"SELECT
                    oxygen_saturation_id,
                    person_id,
                    integrated_id,
                    client_data_id,
                    tag_id,
                    start_time,
                    end_time,
                    update_time,
                    create_time,
                    time_offset,
                    custom,
                    spo2,
                    spo2_max,
                    spo2_min,
                    low_spo2duration,
                    coverage_rate,
                    heart_rate,
                    comment,
                    data_uuid,
                    device_uuid,
                    package_name,
                    createShVer,
                    modify_shver,
                    client_dataver,
                    source,
                    binning_data
                FROM tbl_OxygenSaturation
                WHERE person_id = @PersonId
                ORDER BY start_time DESC;";
        }

        /// <summary>
        /// Generates the SQL command string for updating existing Samsung Health oxygen saturation records in the database.
        /// </summary>
        /// <remarks>Constructs an UPDATE statement targeting the <c>tbl_OxygenSaturation</c> table using parameterized SpO2 metrics
        /// and device metadata, filtered by person ID and data UUID.</remarks>
        /// <returns>A string containing the parameterized SQL update query for oxygen saturation.</returns>
        public string GetSamsungOxygenSaturationDashboardSql()
        {
            return @"SELECT
                    start_time,
                    spo2,
                    spo2_max,
                    spo2_min,
                    low_spo2duration,
                    coverage_rate
                FROM tbl_OxygenSaturation
                WHERE person_id = @PersonId
                ORDER BY start_time DESC;";
        }


        /// <summary>
        /// Retrieves the SQL command string used to delete a specific food intake record from the database by its unique identifier.
        /// </summary>
        /// <returns>A SQL delete command string targeting the <c>tbl_FoodIntake</c> table.</returns>
        public string GetOxygenSaturationDeleteSql()
        {
            return @"DELETE FROM tbl_OxygenSaturation WHERE oxygen_saturation_id=@id";
        }

        #endregion

        #region Samsung Health Step Trend SQL Command

        /// <summary>
        /// Generates the SQL query string to retrieve Samsung Health daily step trend records for a specific person.
        /// </summary>
        /// <remarks>Constructs a SELECT statement targeting the <c>tbl_StepTrend</c> table, filtering by person ID and 
        /// source type <c>-2</c>, ordered ascending by creation time.</remarks>
        /// <returns>A string containing the parameterized SQL query for step trends.</returns>
        public string GetSamsungStepTrendSpecificSql()
        {
            return @"SELECT
                    create_at,
                    source_type,
                    step_count_current,
                    distance_current,
                    calories_current
                    FROM tbl_StepTrend
                    WHERE person_id = @PersonID
                    AND source_type = -2
                    ORDER BY create_at";
        }

        /// <summary>
        /// Generates the SQL command string for updating existing Samsung Health daily step trend records in the database.
        /// </summary>
        /// <remarks>Constructs an UPDATE statement targeting the <c>tbl_StepTrend</c> table using parameterized activity metrics and source metadata, filtered by data UUID.</remarks>
        /// <returns>A string containing the parameterized SQL update query for daily step trends.</returns>
        public string GetSamsungStepTrendUpdateSql()
        {
            return @"UPDATE tbl_StepTrend
                    SET
                        person_id = @PersonID_FK,
                        binning_data = @BinningData,
                        update_at = @UpdateTime,
                        create_at = @CreateTime,
                        source_package = @SourcePkgName,
                        source_type = @SourceType,

                        step_count_current = @StepCount,
                        speed_current = @Speed,
                        distance_current = @Distance,
                        calories_current = @Calorie,

                        device_uuid = @DeviceUuid,
                        package_name = @PkgName,

                        record_date = CURRENT_TIMESTAMP

                    WHERE data_uuid = @DataUuid;";
        }

        /// <summary>
        /// Generates the SQL command string for inserting or updating Samsung Health daily step trend records using an upsert pattern.
        /// </summary>
        /// <remarks>Constructs an INSERT statement targeting the <c>tbl_StepTrend</c> table with conditional <c>ON DUPLICATE KEY UPDATE</c> 
        /// logic based on update timestamps.</remarks>
        /// <returns>A string containing the parameterized SQL upsert query for daily step trends.</returns>
        public string GetSamsungStepTrendUpsertSql()
        {
            return @"INSERT INTO tbl_StepTrend(
                person_id,
                binning_data,
                update_at,
                create_at,
                source_package,
                source_type,

                step_count_current,
                step_count_initial,

                speed_current,
                speed_initial,

                distance_current,
                distance_initial,

                calories_current,
                calories_initial,

                device_uuid,
                package_name,
                data_uuid,
                record_date
            )
            VALUES (
                @PersonID_FK,
                @BinningData,
                @UpdateTime,
                @CreateTime,
                @SourcePkgName,
                @SourceType,

                @StepCount,
                @StepCount,

                @Speed,
                @Speed,

                @Distance,
                @Distance,

                @Calorie,
                @Calorie,

                @DeviceUuid,
                @PkgName,
                @DataUuid,

                CURRENT_TIMESTAMP
            )
            ON DUPLICATE KEY UPDATE

                person_id = person_id,

                step_count_current = @StepCount,
                speed_current = @Speed,
                distance_current = @Distance,
                calories_current = @Calorie,

                update_at = CURRENT_TIMESTAMP,

                record_date = CURRENT_TIMESTAMP;";
        }

        /// <summary>
        /// Generates the SQL query string to retrieve existing Samsung Health daily step trend identifiers for synchronization checks.
        /// </summary>
        /// <remarks>Constructs a SELECT statement targeting the <c>tbl_StepTrend</c> table to fetch data UUIDs and update timestamps for a specific person.</remarks>
        /// <returns>A string containing the SQL query for existing step trend checks.</returns>
        public string GetSamsungStepTrendExistenceCheckSql()
        {
            return @"SELECT
               step_trend_id,
               data_uuid,
               update_at
               FROM tbl_StepTrend
               WHERE person_id = @PersonId;";
        }


        /// <summary>
        /// Generates the SQL query string to retrieve Samsung Health daily step trend records.
        /// </summary>
        /// <remarks>Constructs a SELECT statement targeting the <c>tbl_StepTrend</c> table, filtering by person ID and 
        /// source type <c>-2</c>, ordered ascending by creation time.</remarks>
        /// <returns>A string containing the parameterized SQL query for step trends.</returns>
        public string GetSamsungStepTrendSql()
        {
            return @"
                    SELECT
                    step_trend_id,
                    binning_data,
                    update_at,
                    create_at,
                    source_package,
                    source_type,
                    step_count_current,
                    speed_current,
                    distance_current,
                    calories_current,
                    device_uuid,
                    package_name,
                    data_uuid,
                    record_date
                FROM tbl_StepTrend
                WHERE person_id = @PersonID
                ORDER BY record_date DESC;";
        }

        /// <summary>
        /// Retrieves the SQL command string used to delete a specific step trend record from the database by its unique identifier.
        /// </summary>
        /// <returns>A SQL delete command string targeting the <c>tbl_StepTrend</c> table.</returns>
        public string GetSamsungStepTrendDeleteSql()
        {
            return @"DELETE FROM tbl_StepTrend WHERE step_trend_id=@id";
        }


        #endregion

        #region Samsung Health Exercise SQL Commands

        /// <summary>
        /// Generates the SQL command string for updating existing exercise records in the database.
        /// </summary>
        /// <remarks>Constructs an UPDATE statement targeting the <c>tbl_Exercise</c> table using comprehensive performance and tracking parameters, filtered by data UUID.</remarks>
        /// <returns>A string containing the parameterized SQL update query for exercises.</returns>
        public string GetExerciseUpdateSql()
        {
            return @"UPDATE tbl_Exercise
            SET
                live_data_internal      = @LiveDataInternal,
                mission_value           = @MissionValue,
                race_target             = @RaceTarget,
                subset_data             = @SubsetData,
                start_longitude         = @StartLongitude,
                routine_data_uuid       = @RoutineDataUuid,
                total_calorie           = @TotalCalorie,
                completion_status       = @CompletionStatus,
                pace_info_id            = @PaceInfoId,
                activity_type           = @ActivityType,
                pace_live_data          = @PaceLiveData,
                sensing_status          = @SensingStatus,
                source_type             = @SourceType,
                mission_type            = @MissionType,
                ftp                     = @Ftp,
                tracking_status         = @TrackingStatus,
                program_id              = @ProgramId,
                title                   = @Title,
                reward_status           = @RewardStatus,
                heart_rate_sample_count = @HeartRateSampleCount,
                start_latitude          = @StartLatitude,
                mission_extra_value     = @MissionExtraValue,
                program_schedule_id     = @ProgramScheduleId,
                heart_rate_device_uuid  = @HeartRateDeviceUuid,
                location_data_internal  = @LocationDataInternal,
                custom_id               = @CustomId,
                additional_internal     = @AdditionalInternal,

                duration                = @Duration,
                additional              = @Additional,
                create_sync_version     = @CreateShVer,
                mean_caloric_burn_rate  = @MeanCaloricBurnRate,
                location_data           = @LocationData,
                start_time              = @StartTime,
                exercise_type           = @ExerciseType,
                custom_text             = @Custom,
                max_altitude            = @MaxAltitude,
                incline_distance        = @InclineDistance,
                mean_heart_rate         = @MeanHeartRate,
                count_type              = @CountType,
                mean_rpm                = @MeanRpm,
                min_altitude            = @MinAltitude,
                modify_sync_version     = @ModifyShVer,
                max_heart_rate          = @MaxHeartRate,

                update_at               = @UpdateTime,
                create_at               = @CreateTime,

                client_data_id          = @ClientDataId,
                max_power               = @MaxPower,
                max_speed               = @MaxSpeed,
                mean_cadence            = @MeanCadence,
                min_heart_rate          = @MinHeartRate,
                client_data_version     = @ClientDataVer,
                count_value             = @StepCount,
                distance                = @Distance,
                max_caloric_burn_rate   = @MaxCaloricBurnRate,
                calorie                 = @Calorie,
                max_cadence             = @MaxCadence,
                decline_distance        = @DeclineDistance,
                vo2_max                 = @Vo2Max,
                time_offset             = @TimeOffset,
                device_uuid             = @DeviceUuid,
                max_rpm                 = @MaxRpm,
                comment_text            = @Comment,
                live_data               = @LiveData,
                mean_power              = @MeanPower,
                mean_speed              = @MeanSpeed,
                package_name            = @PkgName,
                altitude_gain           = @AltitudeGain,
                altitude_loss           = @AltitudeLoss,
                exercise_custom_type    = @ExerciseCustomType,
                auxiliary_devices       = @AuxiliaryDevices,
                end_time                = @EndTime,
                sweat_loss              = @SweatLoss

            WHERE data_uuid = @DataUuid;";
        }

        /// <summary>
        /// Generates the SQL command string for inserting or updating Samsung Health exercise records.
        /// </summary>
        /// <remarks>
        /// Inserts a new exercise record and updates the existing record when the same data_uuid already exists.
        /// update_at is always set to CURRENT_TIMESTAMP on updates.
        /// </remarks>
        /// <returns>
        /// A parameterized SQL upsert query.
        /// </returns>
        public string GetSamsungExerciseUpsertSql()
        {
            return @"INSERT INTO tbl_Exercise
                    (
                        person_id,

                        live_data_internal,
                        mission_value,
                        race_target,
                        subset_data,
                        start_longitude,
                        routine_data_uuid,
                        total_calorie,
                        completion_status,
                        pace_info_id,
                        activity_type,
                        pace_live_data,
                        sensing_status,
                        source_type,
                        mission_type,
                        ftp,
                        tracking_status,
                        program_id,
                        title,
                        reward_status,
                        heart_rate_sample_count,
                        start_latitude,
                        mission_extra_value,
                        program_schedule_id,
                        heart_rate_device_uuid,
                        location_data_internal,
                        custom_id,
                        additional_internal,

                        duration,
                        additional,
                        create_sync_version,
                        mean_caloric_burn_rate,
                        location_data,
                        start_time,
                        exercise_type,
                        custom_text,
                        max_altitude,
                        incline_distance,
                        mean_heart_rate,
                        count_type,
                        mean_rpm,
                        min_altitude,
                        modify_sync_version,
                        max_heart_rate,

                        update_at,
                        create_at,

                        client_data_id,
                        max_power,
                        max_speed,
                        mean_cadence,
                        min_heart_rate,
                        client_data_version,
                        count_value,
                        distance,
                        max_caloric_burn_rate,
                        calorie,
                        max_cadence,
                        decline_distance,
                        vo2_max,
                        time_offset,
                        device_uuid,
                        max_rpm,
                        comment_text,
                        live_data,
                        mean_power,
                        mean_speed,
                        package_name,
                        altitude_gain,
                        altitude_loss,
                        exercise_custom_type,
                        auxiliary_devices,
                        end_time,
                        data_uuid,
                        sweat_loss
                    )
                    VALUES
                    (
                        @person_id,

                        @LiveDataInternal,
                        @MissionValue,
                        @RaceTarget,
                        @SubsetData,
                        @StartLongitude,
                        @RoutineDataUuid,
                        @TotalCalorie,
                        @CompletionStatus,
                        @PaceInfoId,
                        @ActivityType,
                        @PaceLiveData,
                        @SensingStatus,
                        @SourceType,
                        @MissionType,
                        @Ftp,
                        @TrackingStatus,
                        @ProgramId,
                        @Title,
                        @RewardStatus,
                        @HeartRateSampleCount,
                        @StartLatitude,
                        @MissionExtraValue,
                        @ProgramScheduleId,
                        @HeartRateDeviceUuid,
                        @LocationDataInternal,
                        @CustomId,
                        @AdditionalInternal,

                        @Duration,
                        @Additional,
                        @CreateShVer,
                        @MeanCaloricBurnRate,
                        @LocationData,
                        @StartTime,
                        @ExerciseType,
                        @Custom,
                        @MaxAltitude,
                        @InclineDistance,
                        @MeanHeartRate,
                        @CountType,
                        @MeanRpm,
                        @MinAltitude,
                        @ModifyShVer,
                        @MaxHeartRate,

                        @UpdateTime,
                        @CreateTime,

                        @ClientDataId,
                        @MaxPower,
                        @MaxSpeed,
                        @MeanCadence,
                        @MinHeartRate,
                        @ClientDataVer,
                        @StepCount,
                        @Distance,
                        @MaxCaloricBurnRate,
                        @Calorie,
                        @MaxCadence,
                        @DeclineDistance,
                        @Vo2Max,
                        @TimeOffset,
                        @DeviceUuid,
                        @MaxRpm,
                        @Comment,
                        @LiveData,
                        @MeanPower,
                        @MeanSpeed,
                        @PkgName,
                        @AltitudeGain,
                        @AltitudeLoss,
                        @ExerciseCustomType,
                        @AuxiliaryDevices,
                        @EndTime,
                        @DataUuid,
                        @SweatLoss
                    )
                    ON DUPLICATE KEY UPDATE
                        live_data_internal     = VALUES(live_data_internal),
                        mission_value          = VALUES(mission_value),
                        race_target            = VALUES(race_target),
                        subset_data            = VALUES(subset_data),
                        start_longitude        = VALUES(start_longitude),
                        routine_data_uuid      = VALUES(routine_data_uuid),
                        total_calorie          = VALUES(total_calorie),
                        completion_status      = VALUES(completion_status),
                        pace_info_id           = VALUES(pace_info_id),
                        activity_type          = VALUES(activity_type),
                        pace_live_data         = VALUES(pace_live_data),
                        sensing_status         = VALUES(sensing_status),
                        source_type            = VALUES(source_type),
                        mission_type           = VALUES(mission_type),
                        ftp                    = VALUES(ftp),
                        tracking_status        = VALUES(tracking_status),
                        program_id             = VALUES(program_id),
                        title                  = VALUES(title),
                        reward_status          = VALUES(reward_status),
                        heart_rate_sample_count= VALUES(heart_rate_sample_count),
                        start_latitude         = VALUES(start_latitude),
                        mission_extra_value    = VALUES(mission_extra_value),
                        program_schedule_id    = VALUES(program_schedule_id),
                        heart_rate_device_uuid = VALUES(heart_rate_device_uuid),
                        location_data_internal = VALUES(location_data_internal),
                        custom_id              = VALUES(custom_id),
                        additional_internal    = VALUES(additional_internal),

                        duration               = VALUES(duration),
                        additional             = VALUES(additional),
                        create_sync_version    = VALUES(create_sync_version),
                        mean_caloric_burn_rate = VALUES(mean_caloric_burn_rate),
                        location_data          = VALUES(location_data),
                        start_time             = VALUES(start_time),
                        exercise_type          = VALUES(exercise_type),
                        custom_text            = VALUES(custom_text),
                        max_altitude           = VALUES(max_altitude),
                        incline_distance       = VALUES(incline_distance),
                        mean_heart_rate        = VALUES(mean_heart_rate),
                        count_type             = VALUES(count_type),
                        mean_rpm               = VALUES(mean_rpm),
                        min_altitude           = VALUES(min_altitude),
                        modify_sync_version    = VALUES(modify_sync_version),
                        max_heart_rate         = VALUES(max_heart_rate),

                        client_data_id         = VALUES(client_data_id),
                        max_power              = VALUES(max_power),
                        max_speed              = VALUES(max_speed),
                        mean_cadence           = VALUES(mean_cadence),
                        min_heart_rate         = VALUES(min_heart_rate),
                        client_data_version    = VALUES(client_data_version),
                        count_value            = VALUES(count_value),
                        distance               = VALUES(distance),
                        max_caloric_burn_rate  = VALUES(max_caloric_burn_rate),
                        calorie                = VALUES(calorie),
                        max_cadence            = VALUES(max_cadence),
                        decline_distance       = VALUES(decline_distance),
                        vo2_max                = VALUES(vo2_max),
                        time_offset            = VALUES(time_offset),
                        device_uuid            = VALUES(device_uuid),
                        max_rpm                = VALUES(max_rpm),
                        comment_text           = VALUES(comment_text),
                        live_data              = VALUES(live_data),
                        mean_power             = VALUES(mean_power),
                        mean_speed             = VALUES(mean_speed),
                        package_name           = VALUES(package_name),
                        altitude_gain          = VALUES(altitude_gain),
                        altitude_loss          = VALUES(altitude_loss),
                        exercise_custom_type   = VALUES(exercise_custom_type),
                        auxiliary_devices      = VALUES(auxiliary_devices),
                        end_time               = VALUES(end_time),
                        sweat_loss             = VALUES(sweat_loss),

                        update_at              = CURRENT_TIMESTAMP;";
        }

        /// <summary>
        /// Generates the SQL query string to retrieve existing exercise identifiers for synchronization checks.
        /// </summary>
        /// <remarks>Constructs a SELECT statement targeting the <c>tbl_Exercise</c> table to fetch data UUIDs and update timestamps for a specific person.</remarks>
        /// <returns>A string containing the SQL query for existing exercise checks.</returns>
        public string GetSamsungExerciseExistenceCheckSql()
        {
            return @"SELECT
               exercise_id,
               data_uuid,
               update_at
               FROM tbl_Exercise
               WHERE person_id = @PersonId;";
        }

        /// <summary>
        /// Retrieves the SQL query string used to fetch all Samsung exercise records for a specific person, ordered by start time descending.
        /// </summary>
        /// <returns>A SQL select query string targeting the <c>tbl_Exercise</c> table.</returns>
        public string GetSamsungExerciseSql()
        {
            return @"SELECT
                        exercise_id,
                        live_data_internal,
                        mission_value,
                        race_target,
                        subset_data,
                        start_longitude,
                        routine_data_uuid,
                        total_calorie,
                        completion_status,
                        pace_info_id,
                        activity_type,
                        pace_live_data,
                        sensing_status,
                        source_type,
                        mission_type,
                        ftp,
                        tracking_status,
                        program_id,
                        title,
                        reward_status,
                        heart_rate_sample_count,
                        start_latitude,
                        mission_extra_value,
                        program_schedule_id,
                        heart_rate_device_uuid,
                        location_data_internal,
                        custom_id,
                        additional_internal,
                        duration,
                        additional,
                        create_sync_version,
                        mean_caloric_burn_rate,
                        location_data,
                        start_time,
                        exercise_type,
                        custom_text,
                        max_altitude,
                        incline_distance,
                        mean_heart_rate,
                        count_type,
                        mean_rpm,
                        min_altitude,
                        modify_sync_version,
                        max_heart_rate,
                        update_at,
                        create_at,
                        client_data_id,
                        max_power,
                        max_speed,
                        mean_cadence,
                        min_heart_rate,
                        client_data_version,
                        count_value,
                        distance,
                        max_caloric_burn_rate,
                        calorie,
                        max_cadence,
                        decline_distance,
                        vo2_max,
                        time_offset,
                        device_uuid,
                        max_rpm,
                        comment_text,
                        live_data,
                        mean_power,
                        mean_speed,
                        package_name,
                        altitude_gain,
                        altitude_loss,
                        exercise_custom_type,
                        auxiliary_devices,
                        end_time,
                        data_uuid,
                        sweat_loss
                    FROM tbl_Exercise
                    WHERE person_id = @PersonID
                    ORDER BY start_time DESC;";
        }

        /// <summary>
        /// Generates the SQL query string used to retrieve essential exercise dashboard metrics for a specific person, ordered by start time ascending.
        /// </summary>
        /// <returns>A SQL select query string targeting the <c>tbl_Exercise</c> table for dashboard aggregation.</returns>
        public string GetSamsungExerciseDashboardSql()
        {
            return @"SELECT
                start_time,
                title,
                duration,
                distance,
                calorie,
                mean_heart_rate,
                max_heart_rate,                    
                min_heart_rate,
                mean_speed,
                exercise_type
            FROM tbl_Exercise
            WHERE person_id = @PersonId
            ORDER BY start_time;";
        }

        /// <summary>
        /// Retrieves the SQL command string used to delete a specific exercise record from the database by its unique identifier.
        /// </summary>
        /// <returns>A SQL delete command string targeting the <c>tbl_Exercise</c> table.</returns>
        public string GetSamsungExerciseDeleteSql()
        {
            return @"DELETE FROM tbl_Exercise WHERE exercise_id=@id";
        }

        #endregion

        #region Samsung Health Food Intake SQL Commands

        /// <summary>
        /// Generates the SQL command string for inserting or updating Samsung Health food intake records using an upsert pattern.
        /// </summary>
        /// <remarks>Constructs an INSERT statement targeting the <c>tbl_FoodIntake</c> table with conditional <c>ON DUPLICATE KEY UPDATE</c> logic based on update timestamps.</remarks>
        /// <returns>A string containing the parameterized SQL upsert query for food intake data.</returns>
        public string GetSamsungFoodIntakeUpsertSql()
        {
            return @"INSERT INTO tbl_FoodIntake(
                person_id,
                create_sync_version,
                start_time,

                amount_current,
                amount_initial,

                custom_text,
                modify_sync_version,

                update_at,
                create_at,

                meal_type,
                client_data_id,
                food_name,
                unit_id,
                client_data_version,

                calories_current,
                calories_initial,

                time_offset,
                device_uuid,
                comment_text,
                package_name,
                data_uuid,
                food_info_id
            )
            VALUES
            (
                @PersonID_FK,
                @CreateShVer,
                @StartTime,

                @Amount,
                @Amount,

                @Custom,
                @ModifyShVer,

                @UpdateTime,
                @CreateTime,

                @MealType,
                @ClientDataId,
                @Name,
                @Unit,
                @ClientDataVer,

                @Calorie,
                @Calorie,

                @TimeOffset,
                @DeviceUuid,
                @Comment,
                @PkgName,
                @DataUuid,
                @FoodInfoId
            )
            ON DUPLICATE KEY UPDATE

                person_id           = VALUES(person_id),
                create_sync_version = VALUES(create_sync_version),
                start_time          = VALUES(start_time),

                amount_current      = VALUES(amount_current),

                custom_text         = VALUES(custom_text),
                modify_sync_version = VALUES(modify_sync_version),

                meal_type           = VALUES(meal_type),
                client_data_id      = VALUES(client_data_id),
                food_name           = VALUES(food_name),
                unit_id             = VALUES(unit_id),
                client_data_version = VALUES(client_data_version),

                calories_current    = VALUES(calories_current),

                time_offset         = VALUES(time_offset),
                device_uuid         = VALUES(device_uuid),
                comment_text        = VALUES(comment_text),
                package_name        = VALUES(package_name),
                food_info_id        = VALUES(food_info_id),

                update_at           = CURRENT_TIMESTAMP;";
        }

        /// <summary>
        /// Generates the SQL command string for updating existing Samsung Health food intake records in the database.
        /// </summary>
        /// <remarks>Constructs an UPDATE statement targeting the <c>tbl_FoodIntake</c> table using parameterized nutritional attributes, filtered by data UUID and person ID.</remarks>
        /// <returns>A string containing the parameterized SQL update query for food intake.</returns>
        public string GetSamsungHealthFoodIntakeUpdateSql()
        {
            return @"UPDATE tbl_FoodIntake
            SET
                create_sync_version = @CreateShVer,
                start_time = @StartTime,

                amount_current = @Amount,

                custom_text = @Custom,
                modify_sync_version = @ModifyShVer,

                update_at = @UpdateTime,
                create_at = @CreateTime,

                meal_type = @MealType,
                client_data_id = @ClientDataId,
                food_name = @Name,
                unit_id = @Unit,
                client_data_version = @ClientDataVer,

                calories_current = @Calorie,

                time_offset = @TimeOffset,
                device_uuid = @DeviceUuid,
                comment_text = @Comment,
                package_name = @PkgName,
                food_info_id = @FoodInfoId

            WHERE
                data_uuid = @DataUuid
                AND person_id = @PersonID_FK;";
        }

        /// <summary>
        /// Generates the SQL query string to retrieve existing food intake identifiers for synchronization checks.
        /// </summary>
        /// <remarks>Constructs a SELECT statement targeting the <c>tbl_FoodIntake</c> table to fetch data UUIDs and update timestamps for a specific person.</remarks>
        /// <returns>A string containing the SQL query for existing food intake checks.</returns>
        public string GetFoodIntakeExistenceCheckSql()
        {
            return @"SELECT
                food_intake_id,
               data_uuid,
               update_at
               FROM tbl_FoodIntake
               WHERE person_id = @PersonId;";
        }

        /// <summary>
        /// Retrieves the SQL query string used to fetch all Samsung food intake records for a specific person, ordered by start time descending.
        /// </summary>
        /// <returns>A SQL select query string targeting the <c>tbl_FoodIntake</c> table.</returns>
        public string GetSamsungFoodIntakeSql()
        {
            return @"SELECT
                    food_intake_id,
                    create_sync_version,
                    start_time,
                    amount_current,
                    custom_text,
                    modify_sync_version,
                    update_at,
                    create_at,
                    meal_type,
                    client_data_id,
                    food_name,
                    unit_id,
                    client_data_version,
                    calories_current,
                    time_offset,
                    device_uuid,
                    comment_text,
                    package_name,
                    data_uuid,
                    food_info_id
              FROM tbl_FoodIntake
              WHERE person_id = @PersonID
              ORDER BY start_time DESC;";
        }

        /// <summary>
        /// Retrieves the SQL command string used to delete a specific food intake record from the database by its unique identifier.
        /// </summary>
        /// <returns>A SQL delete command string targeting the <c>tbl_FoodIntake</c> table.</returns>
        public string GetFoodIntakeDeleteSql()
        {
            return @"DELETE FROM tbl_FoodIntake WHERE food_intake_id=@id";
        }

        #endregion

        #region Samsung Health Food Info SQL Commands

        public string GetFoodInfoExistenceCheckSql()
        {
            return @"SELECT
                food_info_id,
                data_uuid,
                update_at
             FROM tbl_FoodInfo
             WHERE person_id = @PersonId;";
        }

        public string GetSamsungHealthFoodInfoUpdateSql()
        {
            return @"UPDATE tbl_FoodInfo
             SET
                potassium = @Potassium,
                vitamin_a = @VitaminA,
                vitamin_c = @VitaminC,
                vitamin_d = @VitaminD,
                cholesterol = @Cholesterol,

                description = @Description,
                custom = @Custom,
                provider_food_id = @ProviderFoodId,

                metric_serving_amount = @MetricServingAmount,
                metric_serving_unit = @MetricServingUnit,

                sodium = @Sodium,
                dietary_fiber = @DietaryFiber,

                total_fat = @TotalFat,
                monosaturated_fat = @MonosaturatedFat,
                polysaturated_fat = @PolysaturatedFat,
                saturated_fat = @SaturatedFat,
                trans_fat = @TransFat,

                protein = @Protein,
                iron = @Iron,

                sugar = @Sugar,
                added_sugar = @AddedSugar,

                calcium = @Calcium,
                calorie = @Calorie,

                serving_description = @ServingDescription,
                info_provider = @InfoProvider,

                metric_serving_unit = @MetricServingUnit,

                carbohydrate = @Carbohydrate,
                unit_count_per_calorie = @UnitCountPerCalorie,
                default_number_of_serving_unit = @DefaultNumberOfServingUnit,

                name = @Name,
                device_uuid = @DeviceUuid,
                pkg_name = @PkgName,

                update_at = @UpdateTime,
                create_at = @CreateTime

             WHERE data_uuid = @DataUuid
               AND person_id = @PersonID_FK;";
        }

        public string GetSamsungFoodInfoUpsertSql()
        {
            return @"INSERT INTO tbl_FoodInfo
             (
                person_id,

                potassium,
                vitamin_a,
                vitamin_c,
                vitamin_d,
                cholesterol,

                description,
                custom,
                provider_food_id,

                metric_serving_amount,
                metric_serving_unit,

                sodium,
                dietary_fiber,

                total_fat,
                monosaturated_fat,
                polysaturated_fat,
                saturated_fat,
                trans_fat,

                protein,
                iron,

                sugar,
                added_sugar,

                calcium,
                calorie,

                serving_description,
                info_provider,

                name,

                carbohydrate,

                unit_count_per_calorie,
                default_number_of_serving_unit,

                device_uuid,
                pkg_name,

                data_uuid,

                update_at,
                create_at
             )
             VALUES
             (
                @PersonID_FK,

                @Potassium,
                @VitaminA,
                @VitaminC,
                @VitaminD,
                @Cholesterol,

                @Description,
                @Custom,
                @ProviderFoodId,

                @MetricServingAmount,
                @MetricServingUnit,

                @Sodium,
                @DietaryFiber,

                @TotalFat,
                @MonosaturatedFat,
                @PolysaturatedFat,
                @SaturatedFat,
                @TransFat,

                @Protein,
                @Iron,

                @Sugar,
                @AddedSugar,

                @Calcium,
                @Calorie,

                @ServingDescription,
                @InfoProvider,

                @Name,

                @Carbohydrate,

                @UnitCountPerCalorie,
                @DefaultNumberOfServingUnit,

                @DeviceUuid,
                @PkgName,

                @DataUuid,

                @UpdateTime,
                @CreateTime
             )

             ON DUPLICATE KEY UPDATE

                potassium = VALUES(potassium),
                vitamin_a = VALUES(vitamin_a),
                vitamin_c = VALUES(vitamin_c),
                vitamin_d = VALUES(vitamin_d),

                cholesterol = VALUES(cholesterol),

                description = VALUES(description),
                custom = VALUES(custom),
                provider_food_id = VALUES(provider_food_id),

                metric_serving_amount = VALUES(metric_serving_amount),
                metric_serving_unit = VALUES(metric_serving_unit),

                sodium = VALUES(sodium),
                dietary_fiber = VALUES(dietary_fiber),

                total_fat = VALUES(total_fat),
                monosaturated_fat = VALUES(monosaturated_fat),
                polysaturated_fat = VALUES(polysaturated_fat),
                saturated_fat = VALUES(saturated_fat),
                trans_fat = VALUES(trans_fat),

                protein = VALUES(protein),
                iron = VALUES(iron),

                sugar = VALUES(sugar),
                added_sugar = VALUES(added_sugar),

                calcium = VALUES(calcium),
                calorie = VALUES(calorie),

                serving_description = VALUES(serving_description),
                info_provider = VALUES(info_provider),

                name = VALUES(name),

                carbohydrate = VALUES(carbohydrate),

                unit_count_per_calorie = VALUES(unit_count_per_calorie),
                default_number_of_serving_unit = VALUES(default_number_of_serving_unit),

                device_uuid = VALUES(device_uuid),
                pkg_name = VALUES(pkg_name),

                update_at = CURRENT_TIMESTAMP;";
        }

        /// <summary>
        /// Retrieves the SQL query string used to fetch all Samsung food info records for a specific person, ordered by name.
        /// </summary>
        /// <returns>A SQL select query string targeting the <c>tbl_FoodInfo</c> table.</returns>
        public string GetSamsungFoodInfoSql()
        {
            return @"SELECT
                food_info_id,
                person_id,
                potassium,
                vitamin_a,
                vitamin_c,
                vitamin_d,
                cholesterol,
                description,
                custom,
                provider_food_id,
                metric_serving_amount,
                metric_serving_unit,
                sodium,
                dietary_fiber,
                total_fat,
                monosaturated_fat,
                polysaturated_fat,
                saturated_fat,
                trans_fat,
                protein,
                iron,
                sugar,
                added_sugar,
                calcium,
                calorie,
                serving_description,
                info_provider,
                name,
                carbohydrate,
                unit_count_per_calorie,
                default_number_of_serving_unit,
                device_uuid,
                pkg_name,
                data_uuid,
                update_at,
                create_at
          FROM tbl_FoodInfo
          WHERE person_id = @PersonId
          ORDER BY name ASC;";
        }

        /// <summary>
        /// Retrieves the SQL command string used to delete a specific food info record from the database by its unique identifier.
        /// </summary>
        /// <returns>A SQL delete command string targeting the <c>tbl_FoodInfo</c> table.</returns>
        public string GetFoodInfoDeleteSql()
        {
            return @"DELETE FROM tbl_FoodInfo WHERE food_info_id = @id;";
        }


        public string GetSamsungFoodInfoInsertSql()
        {
            return @"INSERT INTO tbl_FoodInfo (
                    person_id, potassium, vitamin_a, vitamin_c, vitamin_d, cholesterol, 
                    description, custom, provider_food_id, metric_serving_amount, metric_serving_unit, 
                    sodium, dietary_fiber, total_fat, monosaturated_fat, polysaturated_fat, 
                    saturated_fat, trans_fat, protein, iron, sugar, added_sugar, calcium, 
                    calorie, serving_description, info_provider, name, carbohydrate, 
                    unit_count_per_calorie, default_number_of_serving_unit, device_uuid, 
                    pkg_name, data_uuid, update_at, create_at
                ) VALUES (
                    @person_id, @potassium, @vitamin_a, @vitamin_c, @vitamin_d, @cholesterol, 
                    @description, @custom, @provider_food_id, @metric_serving_amount, @metric_serving_unit, 
                    @sodium, @dietary_fiber, @total_fat, @monosaturated_fat, @polysaturated_fat, 
                    @saturated_fat, @trans_fat, @protein, @iron, @sugar, @added_sugar, @calcium, 
                    @calorie, @serving_description, @info_provider, @name, @carbohydrate, 
                    @unit_count_per_calorie, @default_number_of_serving_unit, @device_uuid, 
                    @pkg_name, @data_uuid, @update_at, @create_at
                );";
        }


        #endregion

        #region Samsung Health Nutrition SQL Commands

        /// <summary>
        /// Retrieves the SQL query used to check existing nutrition records for a person, 
        /// returning their unique data identifiers and update timestamps.
        /// </summary>
        public string GetFoodNutritionExistenceCheckSql()
        {
            return @"SELECT
                    food_nutrition_id,
                    datauuid,
                    update_time
                 FROM tbl_FoodNutrition
                 WHERE person_id = @PersonId;";
        }

        /// <summary>
        /// Retrieves the SQL command to fully update an existing nutrition record in the database.
        /// </summary>
        public string GetSamsungNutritionUpdateSql()
        {
            return @"UPDATE tbl_FoodNutrition
                     SET
                        magnesium = @Magnesium,
                        potassium = @Potassium,
                        create_sh_ver = @CreateShVer,

                        vitamin_a = @VitaminA,
                        vitamin_c = @VitaminC,
                        vitamin_d = @VitaminD,
                        vitamin_e = @VitaminE,
                        vitamin_k = @VitaminK,
                        vitamin_b12 = @VitaminB12,

                        cholesterol = @Cholesterol,

                        start_time = @StartTime,

                        biotin = @Biotin,
                        phosphorus = @Phosphorus,
                        copper = @Copper,

                        custom = @Custom,

                        thiamin = @Thiamin,
                        folate = @Folate,
                        iodine = @Iodine,
                        niacin = @Niacin,
                        sodium = @Sodium,
                        molybdenum = @Molybdenum,
                        folic_acid = @FolicAcid,

                        modify_sh_ver = @ModifyShVer,

                        dietary_fiber = @DietaryFiber,
                        total_fat = @TotalFat,

                        update_time = @UpdateTime,
                        create_time = @CreateTime,

                        meal_type = @MealType,

                        caffeine = @Caffeine,
                        monosaturated_fat = @MonosaturatedFat,
                        protein = @Protein,
                        manganese = @Manganese,
                        polysaturated_fat = @PolysaturatedFat,
                        iron = @Iron,
                        zinc = @Zinc,
                        riboflavin = @Riboflavin,
                        sugar = @Sugar,

                        title = @Title,

                        added_sugar = @AddedSugar,
                        calories_from_fat = @CaloriesFromFat,
                        calcium = @Calcium,
                        calorie = @Calorie,

                        time_offset = @TimeOffset,

                        deviceuuid = @DeviceUuid,

                        polyunsaturated_fat = @PolyunsaturatedFat,
                        saturated_fat = @SaturatedFat,
                        trans_fat = @TransFat,

                        pkg_name = @PkgName,

                        selenium = @Selenium,
                        vitamin_b6 = @VitaminB6,
                        carbohydrate = @Carbohydrate,
                        unsaturated_fat = @UnsaturatedFat,
                        chloride = @Chloride,
                        pantothenic_acid = @PantothenicAcid,

                        chromium = @Chromium

                     WHERE datauuid = @DataUuid
                       AND person_id = @PersonID_FK;";
        }

        /// <summary>
        /// Retrieves the MySQL-compatible UPSERT (INSERT ... ON DUPLICATE KEY UPDATE) statement 
        /// for synchronizing Samsung Health nutrition records.
        /// </summary>
        public string GetSamsungNutritionUpsertSql()
        {
            return @"INSERT INTO tbl_FoodNutrition
                    (
                    person_id,

                    magnesium,
                    potassium,
                    create_sh_ver,

                    vitamin_a,
                    vitamin_c,
                    vitamin_d,
                    vitamin_e,
                    vitamin_k,
                    vitamin_b12,

                    cholesterol,

                    start_time,

                    biotin,
                    phosphorus,
                    copper,

                    custom,

                    thiamin,
                    folate,
                    iodine,
                    niacin,
                    sodium,
                    molybdenum,
                    folic_acid,

                    modify_sh_ver,

                    dietary_fiber,
                    total_fat,

                    update_time,
                    create_time,

                    meal_type,

                    caffeine,
                    monosaturated_fat,
                    protein,
                    manganese,
                    polysaturated_fat,
                    iron,
                    zinc,
                    riboflavin,
                    sugar,

                    title,

                    added_sugar,
                    calories_from_fat,
                    calcium,
                    calorie,

                    time_offset,

                    deviceuuid,

                    polyunsaturated_fat,
                    saturated_fat,
                    trans_fat,

                    pkg_name,

                    selenium,
                    vitamin_b6,
                    carbohydrate,
                    unsaturated_fat,
                    chloride,
                    pantothenic_acid,

                    datauuid,
                    chromium
                    )
                    VALUES
                    (
                    @PersonID_FK,

                    @Magnesium,
                    @Potassium,
                    @CreateShVer,

                    @VitaminA,
                    @VitaminC,
                    @VitaminD,
                    @VitaminE,
                    @VitaminK,
                    @VitaminB12,

                    @Cholesterol,

                    @StartTime,

                    @Biotin,
                    @Phosphorus,
                    @Copper,

                    @Custom,

                    @Thiamin,
                    @Folate,
                    @Iodine,
                    @Niacin,
                    @Sodium,
                    @Molybdenum,
                    @FolicAcid,

                    @ModifyShVer,

                    @DietaryFiber,
                    @TotalFat,

                    @UpdateTime,
                    @CreateTime,

                    @MealType,

                    @Caffeine,
                    @MonosaturatedFat,
                    @Protein,
                    @Manganese,
                    @PolysaturatedFat,
                    @Iron,
                    @Zinc,
                    @Riboflavin,
                    @Sugar,

                    @Title,

                    @AddedSugar,
                    @CaloriesFromFat,
                    @Calcium,
                    @Calorie,

                    @TimeOffset,

                    @DeviceUuid,

                    @PolyunsaturatedFat,
                    @SaturatedFat,
                    @TransFat,

                    @PkgName,

                    @Selenium,
                    @VitaminB6,
                    @Carbohydrate,
                    @UnsaturatedFat,
                    @Chloride,
                    @PantothenicAcid,

                    @DataUuid,
                    @Chromium
                    )

                    ON DUPLICATE KEY UPDATE

                    magnesium = VALUES(magnesium),
                    potassium = VALUES(potassium),
                    vitamin_a = VALUES(vitamin_a),
                    vitamin_c = VALUES(vitamin_c),
                    vitamin_d = VALUES(vitamin_d),
                    vitamin_e = VALUES(vitamin_e),
                    vitamin_k = VALUES(vitamin_k),
                    vitamin_b12 = VALUES(vitamin_b12),

                    cholesterol = VALUES(cholesterol),

                    biotin = VALUES(biotin),
                    phosphorus = VALUES(phosphorus),
                    copper = VALUES(copper),

                    sodium = VALUES(sodium),

                    dietary_fiber = VALUES(dietary_fiber),
                    total_fat = VALUES(total_fat),

                    monosaturated_fat = VALUES(monosaturated_fat),
                    polysaturated_fat = VALUES(polysaturated_fat),
                    saturated_fat = VALUES(saturated_fat),
                    trans_fat = VALUES(trans_fat),

                    protein = VALUES(protein),
                    iron = VALUES(iron),
                    zinc = VALUES(zinc),

                    sugar = VALUES(sugar),
                    added_sugar = VALUES(added_sugar),

                    calcium = VALUES(calcium),
                    calorie = VALUES(calorie),

                    caffeine = VALUES(caffeine),

                    carbohydrate = VALUES(carbohydrate),

                    selenium = VALUES(selenium),
                    chromium = VALUES(chromium),

                    title = VALUES(title),

                    update_time = VALUES(update_time);";
        }

        /// <summary>
        /// Retrieves the SQL query to fetch all nutrition records for a specific person, ordered by start time descending.
        /// </summary>
        public string GetSamsungNutritionSql()
        {
            return @"SELECT *
                  FROM tbl_FoodNutrition
                  WHERE person_id = @PersonId
                  ORDER BY start_time DESC;";
        }

        /// <summary>
        /// Retrieves the SQL command to delete a specific nutrition record by its primary identifier.
        /// </summary>
        public string GetNutritionDeleteSql()
        {
            return @"DELETE
                FROM tbl_FoodNutrition
                WHERE food_nutrition_id = @Id;";
        }

        /// <summary>
        /// Retrieves the SQL command to insert a new nutrition record into the database.
        /// </summary>
        public string GetSamsungNutritionInsertSql()
        {
            return @"INSERT INTO tbl_FoodNutrition
                    (
                        person_id,

                        magnesium,
                        potassium,
                        create_sh_ver,

                        vitamin_a,
                        vitamin_c,
                        vitamin_d,
                        vitamin_e,
                        vitamin_k,
                        vitamin_b12,

                        cholesterol,

                        start_time,

                        biotin,
                        phosphorus,
                        copper,

                        custom,

                        thiamin,
                        folate,
                        iodine,
                        niacin,
                        sodium,
                        molybdenum,
                        folic_acid,

                        modify_sh_ver,

                        dietary_fiber,
                        total_fat,

                        update_time,
                        create_time,

                        meal_type,

                        caffeine,
                        monosaturated_fat,
                        protein,
                        manganese,
                        polysaturated_fat,
                        iron,
                        zinc,
                        riboflavin,

                        sugar,
                        title,

                        added_sugar,
                        calories_from_fat,
                        calcium,
                        calorie,

                        time_offset,

                        deviceuuid,

                        polyunsaturated_fat,
                        saturated_fat,
                        trans_fat,

                        pkg_name,

                        selenium,
                        vitamin_b6,
                        carbohydrate,
                        unsaturated_fat,
                        chloride,
                        pantothenic_acid,

                        datauuid,
                        chromium
                    )
                    VALUES
                    (
                        @person_id,

                        @magnesium,
                        @potassium,
                        @create_sh_ver,

                        @vitamin_a,
                        @vitamin_c,
                        @vitamin_d,
                        @vitamin_e,
                        @vitamin_k,
                        @vitamin_b12,

                        @cholesterol,

                        @start_time,

                        @biotin,
                        @phosphorus,
                        @copper,

                        @custom,

                        @thiamin,
                        @folate,
                        @iodine,
                        @niacin,
                        @sodium,
                        @molybdenum,
                        @folic_acid,

                        @modify_sh_ver,

                        @dietary_fiber,
                        @total_fat,

                        @update_time,
                        @create_time,

                        @meal_type,

                        @caffeine,
                        @monosaturated_fat,
                        @protein,
                        @manganese,
                        @polysaturated_fat,
                        @iron,
                        @zinc,
                        @riboflavin,

                        @sugar,
                        @title,

                        @added_sugar,
                        @calories_from_fat,
                        @calcium,
                        @calorie,

                        @time_offset,

                        @deviceuuid,

                        @polyunsaturated_fat,
                        @saturated_fat,
                        @trans_fat,

                        @pkg_name,

                        @selenium,
                        @vitamin_b6,
                        @carbohydrate,
                        @unsaturated_fat,
                        @chloride,
                        @pantothenic_acid,

                        @datauuid,
                        @chromium
                    );";
        }


        #endregion

        #region WorkoutLog SQL Commands

        /// <summary>
        /// Generates the SQL query string to retrieve workout log identifiers, UUIDs, and start times for a specific person.
        /// </summary>
        /// <returns>A string containing the SQL query for workout log UUIDs.</returns>
        public string GetWorkoutLogUuidSql()
        {
            return @"SELECT
                  exercise_log_id,
                  uuid,
                  start_time
               FROM tbl_WorkoutLog
               WHERE person_id = @PersonId;";
        }

        /// <summary>
        /// Generates the SQL delete statement to remove a workout log entry by its unique exercise log identifier.
        /// </summary>
        /// <returns>A string containing the parameterized SQL delete query.</returns>
        public string GetWorkoutLogDeleteByWorkoutIdSql()
        {
            return @"DELETE
               FROM tbl_WorkoutLog
               WHERE exercise_log_id = @WorkoutId;";
        }

        /// <summary>
        /// Generates the SQL update statement to modify an existing workout log entry based on its exercise log identifier.
        /// </summary>
        /// <returns>A string containing the parameterized SQL update query.</returns>
        public string GetWorkoutLogUpdateByWorkoutIdSql()
        {
            return @"UPDATE tbl_WorkoutLog
              SET
                  uuid = @Uuid,
                  workout_title = @Title,
                  start_time = @StartTime,
                  end_time = @EndTime,
                  description = @Description,
                  exercise_title = @ExerciseTitle,
                  superset_id = @SupersetId,
                  exercise_notes = @ExerciseNotes,
                  set_index = @SetIndex,
                  set_type = @SetType,
                  weight = @WeightKg,
                  reps = @Reps,
                  distance = @DistanceKm,
                  duration_sec = @DurationSeconds,
                  rpe = @Rpe,
                  update_at = NOW()
              WHERE exercise_log_id = @WorkoutId;";
        }

        /// <summary>
        /// Generates the SQL insert statement to add a new workout log record into the database.
        /// </summary>
        /// <returns>A string containing the parameterized SQL insert query.</returns>
        public string GetWorkoutLogInsertSql()
        {
            return @"INSERT INTO tbl_WorkoutLog
              (
                  person_id,
                  workout_title,
                  start_time,
                  end_time,
                  update_at,
                  description,
                  exercise_title,
                  superset_id,
                  exercise_notes,
                  set_index,
                  set_type,
                  weight,
                  reps,
                  distance,
                  duration_sec,
                  rpe,
                  uuid
              )
              VALUES
              (
                  @PersonID_FK,
                  @Title,
                  @StartTime,
                  @EndTime,
                  NOW(),
                  @Description,
                  @ExerciseTitle,
                  @SupersetId,
                  @ExerciseNotes,
                  @SetIndex,
                  @SetType,
                  @WeightKg,
                  @Reps,
                  @DistanceKm,
                  @DurationSeconds,
                  @Rpe,
                  @Uuid
              );";
        }

        /// <summary>
        /// Generates the SQL command string for inserting or updating Hevy workout application records using an upsert pattern.
        /// </summary>
        /// <remarks>Constructs an INSERT statement targeting the <c>tbl_WorkoutLog</c> table with an <c>ON DUPLICATE KEY UPDATE</c> 
        /// clause that refreshes workout set details and sets the update timestamp.</remarks>
        /// <returns>A string containing the parameterized SQL upsert query for workout tracking data.</returns>
        public string GetWorkoutLogUpsertSql()
        {
            return @"
          INSERT INTO tbl_WorkoutLog
          (
              person_id,
              workout_title,
              start_time,
              end_time,
              update_at,
              description,
              exercise_title,
              superset_id,
              exercise_notes,
              set_index,
              set_type,
              weight,
              reps,
              distance,
              duration_sec,
              rpe,
              uuid
          )
          VALUES
          (
              @PersonID_FK,
              @Title,
              @StartTime,
              @EndTime,
              CURRENT_TIMESTAMP,
              @Description,
              @ExerciseTitle,
              @SupersetId,
              @ExerciseNotes,
              @SetIndex,
              @SetType,
              @WeightKg,
              @Reps,
              @DistanceKm,
              @DurationSeconds,
              @Rpe,
              @Uuid
          )
          ON DUPLICATE KEY UPDATE
              workout_title = VALUES(workout_title),
              description = VALUES(description),
              exercise_notes = VALUES(exercise_notes),
              superset_id = VALUES(superset_id),
              set_type = VALUES(set_type),
              weight_current = VALUES(weight_current),
              reps_current = VALUES(reps),
              distance_current = VALUES(distance),
              duration_sec_current = VALUES(duration),
              rpe_current = VALUES(rpe),
              start_time = VALUES(start_time),
              end_time = VALUES(end_time),
              update_at = CURRENT_TIMESTAMP;";
        }

        /// <summary>
        /// Generates the SQL command string for updating existing Hevy workout set records in the database.
        /// </summary>
        /// <remarks>Constructs an UPDATE statement targeting the <c>tbl_WorkoutLog</c> table using parameterized workout metrics and metadata, 
        /// filtered by person ID, start time, exercise title, and set index.</remarks>
        /// <returns>A string containing the parameterized SQL update query for Hevy workouts.</returns>
        public string GetWorkoutLogUpdateSql()
        {
            return @"UPDATE tbl_WorkoutLog
              SET
                  workout_title = @Title,
                  start_time = @StartTime,
                  end_time = @EndTime,
                  update_at = CURRENT_TIMESTAMP,
                  description = @Description,
                  superset_id = @SupersetId,
                  exercise_notes = @ExerciseNotes,
                  set_type = @SetType,

                  weight = @WeightKg,
                  reps = @Reps,
                  distance = @DistanceKm,
                  duration_sec = @DurationSeconds,
                  rpe = @Rpe

              WHERE
                  person_id = @PersonID
                  AND start_time = @StartTime
                  AND exercise_title = @ExerciseTitle
                  AND set_index = @SetIndex;";
        }

        /// <summary>
        /// Generates the SQL query string to retrieve existing Hevy workout set records for synchronization checks.
        /// </summary>
        /// <remarks>Constructs a SELECT statement targeting the <c>tbl_WorkoutLog</c> table to fetch core timing, exercise details, and performance metrics for a specific person.</remarks>
        /// <returns>A string containing the SQL query for existing Hevy workout checks.</returns>
        public string GetWorkoutLogExistenceCheckSql()
        {
            return @"SELECT
              start_time,
              end_time,
              exercise_title,
              set_index,
              weight,
              reps,
              distance,
              duration_sec,
              rpe
              FROM tbl_WorkoutLog
              WHERE person_id = @PersonId;";
        }

        /// <summary>
        /// Generates the SQL query string to retrieve specific workout set metrics for a person, ordered by start time, exercise title, and set index.
        /// </summary>
        /// <returns>A string containing the parameterized SQL query for specific workout entries.</returns>
        public string GetWorkoutEntriesSpecificSql()
        {
            return @"SELECT
                  start_time,
                  end_time,
                  exercise_title,
                  weight,
                  reps,
                  distance,
                  duration_sec,
                  rpe,
                  set_index
              FROM tbl_WorkoutLog
              WHERE person_id = @PersonID
              ORDER BY start_time,
                       exercise_title,
                       set_index;";
        }

        /// <summary>
        /// Generates the SQL query string to retrieve workout set entries from the Hevy application records for a specific person.
        /// </summary>
        /// <remarks>Constructs a SELECT statement targeting the <c>tbl_WorkoutLog</c> table, filtering by person ID and ordered by start time, exercise title, and set index.</remarks>
        /// <returns>A string containing the parameterized SQL query for workout entries.</returns>
        public string GetWorkoutEntriesSql()
        {
            return @"SELECT
              exercise_log_id,
              workout_title,  
              update_at,
              start_time,
              end_time,
              description,
              exercise_title,
              superset_id,
              exercise_notes,
              set_index,
              set_type,
              weight,
              reps,
              distance,
              duration_sec,
              rpe,
              uuid
          FROM tbl_WorkoutLog
          WHERE person_id = @PersonId
          ORDER BY start_time DESC;";
        }


        #endregion

        #region Cronometer Nutrition SQL Commands

        /// <summary>
        /// Generates the SQL command string for inserting or updating Cronometer
        /// nutrition records using an upsert pattern.
        /// </summary>
        /// <remarks>
        /// Constructs an INSERT statement targeting the
        /// <c>tbl_CronometerNutrition</c> table with
        /// <c>ON DUPLICATE KEY UPDATE</c> logic based on the unique
        /// combination of person ID and entry date.
        /// </remarks>
        /// <returns>
        /// A string containing the parameterized SQL upsert query
        /// for Cronometer nutrition data.
        /// </returns>
        public string GetCronometerNutritionUpsertSql()
        {
            return @"INSERT INTO tbl_CronometerNutrition
            (
                person_id,
                entry_date,
                update_date,
                energy_kcal,
                alcohol_g,
                caffeine_mg,
                oxalate_mg,
                phytate_mg,
                water_g,

                b1_thiamine_mg,
                b2_riboflavin_mg,
                b3_niacin_mg,
                b5_pantothenic_acid_mg,
                b6_pyridoxine_mg,
                b12_cobalamin_ug,
                folate_ug,
                vitamin_a_ug,
                vitamin_c_mg,
                vitamin_d_iu,
                vitamin_e_mg,
                vitamin_k_ug,

                calcium_mg,
                copper_mg,
                iron_mg,
                magnesium_mg,
                manganese_mg,
                phosphorus_mg,
                potassium_mg,
                selenium_ug,
                sodium_mg,
                zinc_mg,

                net_carbs_g,
                carbs_g,
                fiber_g,
                insoluble_fiber_g,
                soluble_fiber_g,
                starch_g,
                sugars_g,
                added_sugars_g,

                fat_g,
                cholesterol_mg,
                monounsaturated_g,
                polyunsaturated_g,
                saturated_g,
                trans_fats_g,
                omega3_g,
                ala_g,
                dha_g,
                epa_g,
                omega6_g,
                aa_g,
                la_g,

                cystine_g,
                histidine_g,
                isoleucine_g,
                leucine_g,
                lysine_g,
                methionine_g,
                phenylalanine_g,
                protein_g,
                threonine_g,
                tryptophan_g,
                tyrosine_g,
                valine_g,

                completed
            )
            VALUES
            (
                @PersonId,
                @EntryDate,
                @UpdateDate,
                @EnergyKcal,
                @AlcoholG,
                @CaffeineMg,
                @OxalateMg,
                @PhytateMg,
                @WaterG,

                @B1ThiamineMg,
                @B2RiboflavinMg,
                @B3NiacinMg,
                @B5PantothenicAcidMg,
                @B6PyridoxineMg,
                @B12CobalaminUg,
                @FolateUg,
                @VitaminAUg,
                @VitaminCMg,
                @VitaminDIU,
                @VitaminEMg,
                @VitaminKUg,

                @CalciumMg,
                @CopperMg,
                @IronMg,
                @MagnesiumMg,
                @ManganeseMg,
                @PhosphorusMg,
                @PotassiumMg,
                @SeleniumUg,
                @SodiumMg,
                @ZincMg,

                @NetCarbsG,
                @CarbsG,
                @FiberG,
                @InsolubleFiberG,
                @SolubleFiberG,
                @StarchG,
                @SugarsG,
                @AddedSugarsG,

                @FatG,
                @CholesterolMg,
                @MonounsaturatedG,
                @PolyunsaturatedG,
                @SaturatedG,
                @TransFatsG,
                @Omega3G,
                @ALAG,
                @DHAG,
                @EPAG,
                @Omega6G,
                @AAG,
                @LAG,

                @CystineG,
                @HistidineG,
                @IsoleucineG,
                @LeucineG,
                @LysineG,
                @MethionineG,
                @PhenylalanineG,
                @ProteinG,
                @ThreonineG,
                @TryptophanG,
                @TyrosineG,
                @ValineG,

                @Completed
            )
            ON DUPLICATE KEY UPDATE

                energy_kcal = VALUES(energy_kcal),
                alcohol_g = VALUES(alcohol_g),
                caffeine_mg = VALUES(caffeine_mg),
                oxalate_mg = VALUES(oxalate_mg),
                phytate_mg = VALUES(phytate_mg),
                water_g = VALUES(water_g),

                b1_thiamine_mg = VALUES(b1_thiamine_mg),
                b2_riboflavin_mg = VALUES(b2_riboflavin_mg),
                b3_niacin_mg = VALUES(b3_niacin_mg),
                b5_pantothenic_acid_mg = VALUES(b5_pantothenic_acid_mg),
                b6_pyridoxine_mg = VALUES(b6_pyridoxine_mg),
                b12_cobalamin_ug = VALUES(b12_cobalamin_ug),
                folate_ug = VALUES(folate_ug),
                vitamin_a_ug = VALUES(vitamin_a_ug),
                vitamin_c_mg = VALUES(vitamin_c_mg),
                vitamin_d_iu = VALUES(vitamin_d_iu),
                vitamin_e_mg = VALUES(vitamin_e_mg),
                vitamin_k_ug = VALUES(vitamin_k_ug),

                calcium_mg = VALUES(calcium_mg),
                copper_mg = VALUES(copper_mg),
                iron_mg = VALUES(iron_mg),
                magnesium_mg = VALUES(magnesium_mg),
                manganese_mg = VALUES(manganese_mg),
                phosphorus_mg = VALUES(phosphorus_mg),
                potassium_mg = VALUES(potassium_mg),
                selenium_ug = VALUES(selenium_ug),
                sodium_mg = VALUES(sodium_mg),
                zinc_mg = VALUES(zinc_mg),

                net_carbs_g = VALUES(net_carbs_g),
                carbs_g = VALUES(carbs_g),
                fiber_g = VALUES(fiber_g),
                insoluble_fiber_g = VALUES(insoluble_fiber_g),
                soluble_fiber_g = VALUES(soluble_fiber_g),
                starch_g = VALUES(starch_g),
                sugars_g = VALUES(sugars_g),
                added_sugars_g = VALUES(added_sugars_g),

                fat_g = VALUES(fat_g),
                cholesterol_mg = VALUES(cholesterol_mg),
                monounsaturated_g = VALUES(monounsaturated_g),
                polyunsaturated_g = VALUES(polyunsaturated_g),
                saturated_g = VALUES(saturated_g),
                trans_fats_g = VALUES(trans_fats_g),
                omega3_g = VALUES(omega3_g),
                ala_g = VALUES(ala_g),
                dha_g = VALUES(dha_g),
                epa_g = VALUES(epa_g),
                omega6_g = VALUES(omega6_g),
                aa_g = VALUES(aa_g),
                la_g = VALUES(la_g),

                cystine_g = VALUES(cystine_g),
                histidine_g = VALUES(histidine_g),
                isoleucine_g = VALUES(isoleucine_g),
                leucine_g = VALUES(leucine_g),
                lysine_g = VALUES(lysine_g),
                methionine_g = VALUES(methionine_g),
                phenylalanine_g = VALUES(phenylalanine_g),
                protein_g = VALUES(protein_g),
                threonine_g = VALUES(threonine_g),
                tryptophan_g = VALUES(tryptophan_g),
                tyrosine_g = VALUES(tyrosine_g),
                valine_g = VALUES(valine_g),

                completed = VALUES(completed);";
        }

        /// <summary>
        /// Generates the SQL command string for updating existing Cronometer
        /// nutrition records in the database.
        /// </summary>
        /// <remarks>
        /// Constructs an UPDATE statement targeting the
        /// <c>tbl_CronometerNutrition</c> table using parameterized
        /// nutritional attributes, filtered by person ID and entry date.
        /// </remarks>
        /// <returns>
        /// A string containing the parameterized SQL update query
        /// for Cronometer nutrition data.
        /// </returns>
        public string GetCronometerNutritionUpdateSql()
        {
                    return @"UPDATE tbl_CronometerNutrition
            SET
                energy_kcal = @EnergyKcal,
                alcohol_g = @AlcoholG,
                caffeine_mg = @CaffeineMg,
                oxalate_mg = @OxalateMg,
                phytate_mg = @PhytateMg,
                water_g = @WaterG,

                b1_thiamine_mg = @B1ThiamineMg,
                b2_riboflavin_mg = @B2RiboflavinMg,
                b3_niacin_mg = @B3NiacinMg,
                b5_pantothenic_acid_mg = @B5PantothenicAcidMg,
                b6_pyridoxine_mg = @B6PyridoxineMg,
                b12_cobalamin_ug = @B12CobalaminUg,
                folate_ug = @FolateUg,
                vitamin_a_ug = @VitaminAUg,
                vitamin_c_mg = @VitaminCMg,
                vitamin_d_iu = @VitaminDIU,
                vitamin_e_mg = @VitaminEMg,
                vitamin_k_ug = @VitaminKUg,

                calcium_mg = @CalciumMg,
                copper_mg = @CopperMg,
                iron_mg = @IronMg,
                magnesium_mg = @MagnesiumMg,
                manganese_mg = @ManganeseMg,
                phosphorus_mg = @PhosphorusMg,
                potassium_mg = @PotassiumMg,
                selenium_ug = @SeleniumUg,
                sodium_mg = @SodiumMg,
                zinc_mg = @ZincMg,

                net_carbs_g = @NetCarbsG,
                carbs_g = @CarbsG,
                fiber_g = @FiberG,
                insoluble_fiber_g = @InsolubleFiberG,
                soluble_fiber_g = @SolubleFiberG,
                starch_g = @StarchG,
                sugars_g = @SugarsG,
                added_sugars_g = @AddedSugarsG,

                fat_g = @FatG,
                cholesterol_mg = @CholesterolMg,
                monounsaturated_g = @MonounsaturatedG,
                polyunsaturated_g = @PolyunsaturatedG,
                saturated_g = @SaturatedG,
                trans_fats_g = @TransFatsG,
                omega3_g = @Omega3G,
                ala_g = @ALAG,
                dha_g = @DHAG,
                epa_g = @EPAG,
                omega6_g = @Omega6G,
                aa_g = @AAG,
                la_g = @LAG,

                cystine_g = @CystineG,
                histidine_g = @HistidineG,
                isoleucine_g = @IsoleucineG,
                leucine_g = @LeucineG,
                lysine_g = @LysineG,
                methionine_g = @MethionineG,
                phenylalanine_g = @PhenylalanineG,
                protein_g = @ProteinG,
                threonine_g = @ThreonineG,
                tryptophan_g = @TryptophanG,
                tyrosine_g = @TyrosineG,
                valine_g = @ValineG,

                completed = @Completed

            WHERE
                entry_date = @EntryDate
                AND person_id = @PersonId;";
        }

        /// <summary>
        /// Generates the SQL query string to retrieve existing Cronometer
        /// nutrition identifiers for synchronization checks.
        /// </summary>
        /// <remarks>
        /// Constructs a SELECT statement targeting the
        /// <c>tbl_CronometerNutrition</c> table to fetch record identifiers
        /// and entry dates for a specific person.
        /// </remarks>
        /// <returns>
        /// A string containing the SQL query for existing
        /// Cronometer nutrition checks.
        /// </returns>
        public string GetCronometerNutritionExistenceCheckSql()
        {
            return @"SELECT
                    cronometer_nutrition_id,
                    entry_date,
                    uuid
                FROM tbl_CronometerNutrition
                WHERE person_id = @PersonId;";
        }

        /// <summary>
        /// Retrieves the SQL query string used to fetch all Cronometer
        /// nutrition records for a specific person, ordered by entry date descending.
        /// </summary>
        /// <returns>
        /// A SQL select query string targeting the
        /// <c>tbl_CronometerNutrition</c> table.
        /// </returns>
        public string GetCronometerNutritionSql()
        {
                return @"SELECT
            cronometer_nutrition_id,
            person_id,
            entry_date,

            energy_kcal,
            alcohol_g,
            caffeine_mg,
            oxalate_mg,
            phytate_mg,
            water_g,

            b1_thiamine_mg,
            b2_riboflavin_mg,
            b3_niacin_mg,
            b5_pantothenic_acid_mg,
            b6_pyridoxine_mg,
            b12_cobalamin_ug,
            folate_ug,
            vitamin_a_ug,
            vitamin_c_mg,
            vitamin_d_iu,
            vitamin_e_mg,
            vitamin_k_ug,

            calcium_mg,
            copper_mg,
            iron_mg,
            magnesium_mg,
            manganese_mg,
            phosphorus_mg,
            potassium_mg,
            selenium_ug,
            sodium_mg,
            zinc_mg,

            net_carbs_g,
            carbs_g,
            fiber_g,
            insoluble_fiber_g,
            soluble_fiber_g,
            starch_g,
            sugars_g,
            added_sugars_g,

            fat_g,
            cholesterol_mg,
            monounsaturated_g,
            polyunsaturated_g,
            saturated_g,
            trans_fats_g,
            omega3_g,
            ala_g,
            dha_g,
            epa_g,
            omega6_g,
            aa_g,
            la_g,

            cystine_g,
            histidine_g,
            isoleucine_g,
            leucine_g,
            lysine_g,
            methionine_g,
            phenylalanine_g,
            protein_g,
            threonine_g,
            tryptophan_g,
            tyrosine_g,
            valine_g,

            completed

        FROM tbl_CronometerNutrition
        WHERE person_id = @PersonId
        ORDER BY entry_date DESC;";
        }

        /// <summary>
        /// Retrieves the SQL command string used to delete a specific
        /// Cronometer nutrition record from the database by its unique identifier.
        /// </summary>
        /// <returns>
        /// A SQL delete command string targeting the
        /// <c>tbl_CronometerNutrition</c> table.
        /// </returns>
        public string GetCronometerNutritionDeleteSql()
        {
            return @"DELETE FROM tbl_CronometerNutrition
             WHERE cronometer_nutrition_id = @id;";
        }

        #endregion
    }
}
