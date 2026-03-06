-- Seed Data for Conceptify
-- Initial data for CBSE and other boards

-- ============================================
-- 1. INSERT SYLLABUS BOARDS
-- ============================================

INSERT INTO syllabus_boards (board_code, board_name, country, description) VALUES
('CBSE', 'Central Board of Secondary Education', 'India', 'National level board of education in India'),
('ICSE', 'Indian Certificate of Secondary Education', 'India', 'Private board of education in India'),
('IB', 'International Baccalaureate', 'International', 'International educational foundation'),
('STATE_AP', 'Andhra Pradesh State Board', 'India', 'State board for Andhra Pradesh'),
('STATE_TN', 'Tamil Nadu State Board', 'India', 'State board for Tamil Nadu'),
('STATE_KA', 'Karnataka State Board', 'India', 'State board for Karnataka'),
('STATE_MH', 'Maharashtra State Board', 'India', 'State board for Maharashtra');

-- ============================================
-- 2. INSERT CLASSES FOR CBSE (5-10)
-- ============================================

INSERT INTO classes (board_id, class_number, class_name, description) VALUES
((SELECT board_id FROM syllabus_boards WHERE board_code = 'CBSE'), 5, 'Class 5', 'Primary level'),
((SELECT board_id FROM syllabus_boards WHERE board_code = 'CBSE'), 6, 'Class 6', 'Middle school'),
((SELECT board_id FROM syllabus_boards WHERE board_code = 'CBSE'), 7, 'Class 7', 'Middle school'),
((SELECT board_id FROM syllabus_boards WHERE board_code = 'CBSE'), 8, 'Class 8', 'Middle school'),
((SELECT board_id FROM syllabus_boards WHERE board_code = 'CBSE'), 9, 'Class 9', 'Secondary level'),
((SELECT board_id FROM syllabus_boards WHERE board_code = 'CBSE'), 10, 'Class 10', 'Secondary level');

-- ============================================
-- 3. INSERT SUBJECTS FOR CBSE CLASS 6
-- ============================================

INSERT INTO subjects (class_id, subject_code, subject_name, description) VALUES
((SELECT class_id FROM classes WHERE class_number = 6 AND board_id = (SELECT board_id FROM syllabus_boards WHERE board_code = 'CBSE')), 
 'MATH6', 'Mathematics', 'Numbers, Algebra, Geometry'),
((SELECT class_id FROM classes WHERE class_number = 6 AND board_id = (SELECT board_id FROM syllabus_boards WHERE board_code = 'CBSE')), 
 'SCI6', 'Science', 'Physics, Chemistry, Biology'),
((SELECT class_id FROM classes WHERE class_number = 6 AND board_id = (SELECT board_id FROM syllabus_boards WHERE board_code = 'CBSE')), 
 'SST6', 'Social Science', 'History, Geography, Civics'),
((SELECT class_id FROM classes WHERE class_number = 6 AND board_id = (SELECT board_id FROM syllabus_boards WHERE board_code = 'CBSE')), 
 'ENG6', 'English', 'Grammar, Literature, Writing'),
((SELECT class_id FROM classes WHERE class_number = 6 AND board_id = (SELECT board_id FROM syllabus_boards WHERE board_code = 'CBSE')), 
 'HIN6', 'Hindi', 'Grammar, Literature');

-- ============================================
-- 4. SAMPLE CHAPTERS FOR SCIENCE CLASS 6
-- ============================================

INSERT INTO chapters (subject_id, chapter_number, chapter_name, description, estimated_hours) VALUES
((SELECT subject_id FROM subjects WHERE subject_code = 'SCI6'), 1, 'Food: Where Does It Come From?', 'Sources of food and food materials', 4.0),
((SELECT subject_id FROM subjects WHERE subject_code = 'SCI6'), 2, 'Components of Food', 'Nutrients and balanced diet', 5.0),
((SELECT subject_id FROM subjects WHERE subject_code = 'SCI6'), 3, 'Fibre to Fabric', 'Plant and animal fibres', 4.5),
((SELECT subject_id FROM subjects WHERE subject_code = 'SCI6'), 4, 'Sorting Materials into Groups', 'Properties of materials', 5.0),
((SELECT subject_id FROM subjects WHERE subject_code = 'SCI6'), 5, 'Separation of Substances', 'Methods of separation', 6.0),
((SELECT subject_id FROM subjects WHERE subject_code = 'SCI6'), 6, 'Changes Around Us', 'Physical and chemical changes', 4.0),
((SELECT subject_id FROM subjects WHERE subject_code = 'SCI6'), 7, 'Getting to Know Plants', 'Parts of plants and their functions', 5.0),
((SELECT subject_id FROM subjects WHERE subject_code = 'SCI6'), 8, 'Body Movements', 'Human body and movement', 4.0),
((SELECT subject_id FROM subjects WHERE subject_code = 'SCI6'), 9, 'The Living Organisms and Their Surroundings', 'Habitat and adaptation', 5.0),
((SELECT subject_id FROM subjects WHERE subject_code = 'SCI6'), 10, 'Motion and Measurement of Distances', 'Types of motion and measurement', 5.0),
((SELECT subject_id FROM subjects WHERE subject_code = 'SCI6'), 11, 'Light, Shadows and Reflections', 'Properties of light', 4.5),
((SELECT subject_id FROM subjects WHERE subject_code = 'SCI6'), 12, 'Electricity and Circuits', 'Electric circuits and conductors', 5.0),
((SELECT subject_id FROM subjects WHERE subject_code = 'SCI6'), 13, 'Fun with Magnets', 'Properties of magnets', 3.5),
((SELECT subject_id FROM subjects WHERE subject_code = 'SCI6'), 14, 'Water', 'Water cycle and conservation', 4.0),
((SELECT subject_id FROM subjects WHERE subject_code = 'SCI6'), 15, 'Air Around Us', 'Composition and properties of air', 4.0),
((SELECT subject_id FROM subjects WHERE subject_code = 'SCI6'), 16, 'Garbage In, Garbage Out', 'Waste management', 3.0);

-- ============================================
-- 5. SAMPLE TOPICS FOR CHAPTER: WATER
-- ============================================

INSERT INTO topics (chapter_id, topic_name, topic_order, definition, explanation, extended_understanding, keywords, difficulty_level) VALUES
((SELECT chapter_id FROM chapters WHERE chapter_number = 14 AND subject_id = (SELECT subject_id FROM subjects WHERE subject_code = 'SCI6')),
 'Water Cycle', 1, 
 'The continuous movement of water on, above and below the surface of the Earth.',
 'Water evaporates from water bodies, forms clouds, and returns to earth as rain or snow. This cycle repeats continuously.',
 'The water cycle involves evaporation, condensation, precipitation, and collection. It is powered by the sun and is essential for life on Earth.',
 ARRAY['evaporation', 'condensation', 'precipitation', 'water cycle', 'rain'],
 'Medium'),
((SELECT chapter_id FROM chapters WHERE chapter_number = 14 AND subject_id = (SELECT subject_id FROM subjects WHERE subject_code = 'SCI6')),
 'Evaporation', 2,
 'The process by which water changes from liquid to gas or vapor.',
 'When water is heated by the sun, it turns into water vapor and rises into the air.',
 'Evaporation happens faster when temperature is high, surface area is large, and wind speed is high. It is a cooling process.',
 ARRAY['evaporation', 'water vapor', 'heat', 'cooling'],
 'Easy'),
((SELECT chapter_id FROM chapters WHERE chapter_number = 14 AND subject_id = (SELECT subject_id FROM subjects WHERE subject_code = 'SCI6')),
 'Condensation', 3,
 'The process by which water vapor in the air is changed into liquid water.',
 'When water vapor cools down, it changes back into tiny water droplets that form clouds.',
 'Condensation is the opposite of evaporation. You can see it on cold glass surfaces or mirrors in bathrooms.',
 ARRAY['condensation', 'clouds', 'water droplets', 'cooling'],
 'Easy'),
((SELECT chapter_id FROM chapters WHERE chapter_number = 14 AND subject_id = (SELECT subject_id FROM subjects WHERE subject_code = 'SCI6')),
 'Precipitation', 4,
 'Water released from clouds in the form of rain, snow, sleet or hail.',
 'When water droplets in clouds become too heavy, they fall to the ground as rain, snow, or hail.',
 'Precipitation is essential for replenishing water sources on Earth. Different forms depend on temperature.',
 ARRAY['precipitation', 'rain', 'snow', 'hail', 'weather'],
 'Medium'),
((SELECT chapter_id FROM chapters WHERE chapter_number = 14 AND subject_id = (SELECT subject_id FROM subjects WHERE subject_code = 'SCI6')),
 'Water Conservation', 5,
 'The practice of using water efficiently to reduce unnecessary water usage.',
 'We should save water by fixing leaks, turning off taps, and using water wisely because fresh water is limited.',
 'Only 1% of Earth''s water is available as fresh water. Conservation methods include rainwater harvesting, drip irrigation, and reusing water.',
 ARRAY['conservation', 'save water', 'rainwater harvesting', 'water scarcity'],
 'Easy');

-- ============================================
-- 6. SAMPLE FLASHCARDS
-- ============================================

INSERT INTO flashcards (topic_id, question, answer, hint, difficulty_level) VALUES
((SELECT topic_id FROM topics WHERE topic_name = 'Water Cycle'), 
 'What is the water cycle?', 
 'The continuous movement of water on, above and below the surface of the Earth through evaporation, condensation, and precipitation.',
 'Think about how water moves from oceans to clouds to rain',
 'Easy'),
((SELECT topic_id FROM topics WHERE topic_name = 'Evaporation'), 
 'What is evaporation?', 
 'The process by which water changes from liquid to gas or vapor when heated.',
 'What happens to water when it gets hot?',
 'Easy'),
((SELECT topic_id FROM topics WHERE topic_name = 'Condensation'), 
 'What is condensation?', 
 'The process by which water vapor cools down and changes into liquid water droplets.',
 'What happens when water vapor cools?',
 'Easy');

-- ============================================
-- 7. SAMPLE QUIZ
-- ============================================

INSERT INTO quizzes (chapter_id, quiz_name, quiz_type, duration_minutes, total_marks, passing_marks) VALUES
((SELECT chapter_id FROM chapters WHERE chapter_number = 14 AND subject_id = (SELECT subject_id FROM subjects WHERE subject_code = 'SCI6')),
 'Water - Chapter Quiz', 'Chapter-wise', 20, 10, 4);

INSERT INTO quiz_questions (quiz_id, topic_id, question_text, question_type, option_a, option_b, option_c, option_d, correct_answer, explanation, marks, difficulty_level) VALUES
((SELECT quiz_id FROM quizzes WHERE quiz_name = 'Water - Chapter Quiz'),
 (SELECT topic_id FROM topics WHERE topic_name = 'Water Cycle'),
 'What powers the water cycle?',
 'MCQ',
 'The Moon',
 'The Sun',
 'Wind',
 'Ocean currents',
 'B',
 'The Sun provides heat energy that causes evaporation, which drives the water cycle.',
 1,
 'Easy'),
((SELECT quiz_id FROM quizzes WHERE quiz_name = 'Water - Chapter Quiz'),
 (SELECT topic_id FROM topics WHERE topic_name = 'Evaporation'),
 'Evaporation is faster when temperature is high.',
 'True/False',
 'True',
 'False',
 NULL,
 NULL,
 'A',
 'Higher temperature provides more energy for water molecules to escape as vapor.',
 1,
 'Easy'),
((SELECT quiz_id FROM quizzes WHERE quiz_name = 'Water - Chapter Quiz'),
 (SELECT topic_id FROM topics WHERE topic_name = 'Precipitation'),
 'Which of these is NOT a form of precipitation?',
 'MCQ',
 'Rain',
 'Snow',
 'Fog',
 'Hail',
 'C',
 'Fog is condensed water vapor near the ground, not precipitation falling from clouds.',
 1,
 'Medium');
