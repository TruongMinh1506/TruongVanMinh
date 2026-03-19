CREATE DATABASE ChatApp;
GO

USE ChatApp;
GO

CREATE TABLE users (
    id INT IDENTITY(1,1) PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password VARCHAR(100) NOT NULL
);
GO

CREATE TABLE Messages (
    id INT IDENTITY(1,1) PRIMARY KEY,
    sender VARCHAR(50) NOT NULL,
    receiver VARCHAR(50) NOT NULL,
    content NVARCHAR(1000) NOT NULL,
    timeSent DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_Messages_Sender
        FOREIGN KEY (sender) REFERENCES users(username),

    CONSTRAINT FK_Messages_Receiver
        FOREIGN KEY (receiver) REFERENCES users(username)
);
GO

SELECT * FROM users;
SELECT * FROM Messages;
delete from Messages;
delete from users;
