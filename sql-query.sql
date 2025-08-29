CREATE DATABASE WatchList;

USE WatchList;

CREATE TABLE Movies ( 
    MovieID INT PRIMARY KEY IDENTITY(1,1),
    Title VARCHAR(255) NOT NULL,
    ReleaseYear INT,
    Director VARCHAR(100),
    Rating DECIMAL(3,1) CHECK (Rating BETWEEN 0 AND 10),
    DurationMinutes INT,
    Language VARCHAR(50),
    Description TEXT

);

CREATE TABLE Anime ( 
    AnimeID INT PRIMARY KEY IDENTITY(1,1),
    Title VARCHAR(255) NOT NULL,  
    Episodes INT,
    Studio VARCHAR(100),
    ReleaseYear INT,
    Rating DECIMAL(3,1) CHECK (Rating BETWEEN 0 AND 10),
    DurationMinutes INT,
    Language VARCHAR(50),
    Description TEXT

);

CREATE TABLE WatchListUser ( 
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username VARCHAR(50) NOT NULL UNIQUE,
    FirstName VARCHAR(50),
    LastName VARCHAR(50)
);

CREATE TABLE MoviesList ( 
    MoviesListID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT NOT NULL,
    MovieID INT NOT NULL,
    Status NVARCHAR(20) NOT NULL,
    FOREIGN KEY (UserID) REFERENCES WatchListUser(UserID),
    FOREIGN KEY (MovieID) REFERENCES Movies(MovieID)
);

CREATE TABLE AnimeList ( 
    WatchListID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT NOT NULL,
    MovieID INT,
    AnimeID INT,
    Status NVARCHAR(20) NOT NULL,
    FOREIGN KEY (UserID) REFERENCES WatchListUser(UserID),
    FOREIGN KEY (AnimeID) REFERENCES Anime(AnimeID)
);

CREATE TABLE Status ( 
    StatusID INT PRIMARY KEY IDENTITY(1,1),
    StatusName NVARCHAR(20) NOT NULL CHECK (StatusName IN ('Watching', 'Completed', 'On Hold', 'Dropped', 'Plan to Watch'))
);

INSERT INTO Status (StatusName) VALUES 
('Watching'), 
('Completed'), 
('On Hold'), 
('Dropped'), 
('Plan to Watch');

CREATE TABLE Genres (
    GenreID INT PRIMARY KEY IDENTITY(1,1),
    GenreName VARCHAR(100) NOT NULL UNIQUE
);


CREATE TABLE MovieGenres (
    MovieID INT NOT NULL,
    GenreID INT NOT NULL,
    PRIMARY KEY (MovieID, GenreID),
    FOREIGN KEY (MovieID) REFERENCES Movies(MovieID),
    FOREIGN KEY (GenreID) REFERENCES Genres(GenreID)
);


CREATE TABLE AnimeGenres (
    AnimeID INT NOT NULL,
    GenreID INT NOT NULL,
    PRIMARY KEY (AnimeID, GenreID),
    FOREIGN KEY (AnimeID) REFERENCES Anime(AnimeID),
    FOREIGN KEY (GenreID) REFERENCES Genres(GenreID)
);

-- ==========================================
-- GENRES (complete upfront list, realistic set)
-- ==========================================
INSERT INTO Genres (GenreName) VALUES
('Sci-Fi'),
('Thriller'),
('Action'),
('Fantasy'),
('Adventure'),
('Supernatural'),
('Comedy'),
('Drama'),
('Romance'),
('Horror'),
('Mystery'),
('Psychological');

-- Insert 5 movies
INSERT INTO Movies (Title, ReleaseYear, Director, Rating, DurationMinutes, Language, Description) VALUES
('Inception', 2010, 'Christopher Nolan', 8.8, 148, 'English', 'A thief steals corporate secrets through dream-sharing technology.'),
('Parasite', 2019, 'Bong Joon-ho', 8.6, 132, 'Korean', 'A poor family infiltrates a wealthy household.'),
('The Dark Knight', 2008, 'Christopher Nolan', 9.0, 152, 'English', 'Batman faces off with the Joker in Gotham.'),
('Heneral Luna', 2015, 'Jerrold Tarog', 8.7, 118, 'Filipino', 'A general fights for independence during the Philippine-American war.'),
('Everything Everywhere All At Once', 2022, 'Daniel Kwan & Daniel Scheinert', 8.1, 139, 'English', 'A woman discovers multiverses while doing her taxes.');

-- Insert 5 anime
INSERT INTO Anime (Title, Episodes, Studio, ReleaseYear, Rating, DurationMinutes, Language, Description) VALUES
('Attack on Titan', 75, 'Wit Studio / MAPPA', 2013, 9.0, 24, 'Japanese', 'Humanity battles titans threatening extinction.'),
('Fullmetal Alchemist: Brotherhood', 64, 'Bones', 2009, 9.1, 24, 'Japanese', 'Two brothers use alchemy in search of the Philosopher''s Stone.'),
('Jujutsu Kaisen', 47, 'MAPPA', 2020, 8.6, 24, 'Japanese', 'A boy gains cursed energy powers to fight monsters.'),
('Demon Slayer: Kimetsu no Yaiba', 55, 'Ufotable', 2019, 8.7, 24, 'Japanese', 'A boy becomes a demon slayer to save his sister.'),
('Death Note', 37, 'Madhouse', 2006, 8.9, 24, 'Japanese', 'A student finds a notebook that kills anyone whose name is written in it.');

-- Insert 5 users
INSERT INTO WatchListUser (Username, FirstName, LastName) VALUES
('mika.santos', 'Mika', 'Santos'),
('carlo.dc', 'Carlo', 'Dela Cruz'),
('kenji.tnk', 'Kenji', 'Tanaka'),
('alyssa.r', 'Alyssa', 'Reyes'),
('miguel.l', 'Miguel', 'Lopez');

-- Insert 5 movies list
INSERT INTO MoviesList (UserID, MovieID, Status) VALUES
(1, 1, 'Completed'),
(2, 2, 'Watching'),
(3, 3, 'Plan to Watch'),
(4, 4, 'Completed'),
(5, 5, 'Dropped');

-- Insert 5 anime list
INSERT INTO AnimeList (UserID, MovieID, AnimeID, Status) VALUES
(1, NULL, 1, 'Watching'),
(2, NULL, 2, 'Completed'),
(3, NULL, 3, 'On Hold'),
(4, NULL, 4, 'Watching'),
(5, NULL, 5, 'Plan to Watch');

INSERT INTO MovieGenres (MovieID, GenreID)
SELECT 1, GenreID FROM Genres WHERE GenreName = 'Sci-Fi'
UNION ALL
SELECT 1, GenreID FROM Genres WHERE GenreName = 'Thriller'
UNION ALL
SELECT 2, GenreID FROM Genres WHERE GenreName = 'Drama'
UNION ALL
SELECT 2, GenreID FROM Genres WHERE GenreName = 'Mystery'
UNION ALL
SELECT 3, GenreID FROM Genres WHERE GenreName = 'Action'
UNION ALL
SELECT 3, GenreID FROM Genres WHERE GenreName = 'Thriller'
UNION ALL
SELECT 4, GenreID FROM Genres WHERE GenreName = 'Drama'
UNION ALL
SELECT 4, GenreID FROM Genres WHERE GenreName = 'Action'
UNION ALL
SELECT 5, GenreID FROM Genres WHERE GenreName = 'Sci-Fi'
UNION ALL
SELECT 5, GenreID FROM Genres WHERE GenreName = 'Comedy';

INSERT INTO AnimeGenres (AnimeID, GenreID)
SELECT 1, GenreID FROM Genres WHERE GenreName = 'Action'
UNION ALL
SELECT 1, GenreID FROM Genres WHERE GenreName = 'Drama'
UNION ALL
SELECT 2, GenreID FROM Genres WHERE GenreName = 'Adventure'
UNION ALL
SELECT 2, GenreID FROM Genres WHERE GenreName = 'Fantasy'
UNION ALL
SELECT 3, GenreID FROM Genres WHERE GenreName = 'Action'
UNION ALL
SELECT 3, GenreID FROM Genres WHERE GenreName = 'Supernatural'
UNION ALL
SELECT 4, GenreID FROM Genres WHERE GenreName = 'Fantasy'
UNION ALL
SELECT 4, GenreID FROM Genres WHERE GenreName = 'Action'
UNION ALL
SELECT 5, GenreID FROM Genres WHERE GenreName = 'Mystery'
UNION ALL
SELECT 5, GenreID FROM Genres WHERE GenreName = 'Psychological';

SELECT * FROM WatchListUser;
SELECT * FROM Movies;
SELECT * FROM Anime;

SELECT * FROM MoviesList
JOIN WatchListUser ON MoviesList.UserID = WatchListUser.UserID

SELECT * FROM MovieGenres;

SELECT * FROM AnimeGenres
JOIN Anime ON AnimeGenres.AnimeID = Anime.AnimeID
JOIN Genres ON AnimeGenres.GenreID = Genres.GenreID;

SELECT * FROM AnimeList
JOIN WatchListUser ON AnimeList.UserID = WatchListUser.UserID WHERE AnimeList.AnimeID = 1;

SELECT * FROM AnimeGenres
JOIN Anime ON AnimeGenres.AnimeID = Anime.AnimeID
JOIN Genres ON AnimeGenres.GenreID = Genres.GenreID
WHERE Genres.GenreName = 'Fantasy';

SELECT * FROM AnimeList
JOIN Anime ON AnimeList.AnimeID = Anime.AnimeID;

SELECT * FROM WatchListUser
JOIN MoviesList ON WatchListUser.UserID = MoviesList.UserID
