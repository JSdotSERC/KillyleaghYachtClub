Create database KillyleaghVolunteers


Use KillyleaghVolunteers


Create table [dbo].[Volunteers]
(
[Volunteer ID] INT IDENTITY(1000,1) NOT NULL,
[Forename] VARCHAR(50) NOT NULL,
[Surname] VARCHAR (50) NOT NULL, 
[DOB] DATETIME NOT NULL,
[AddressLine1] VARCHAR(50) NOT NULL,
[AddressLine2] VARCHAR(50) NULL,
[Town] VARCHAR(50) NOT NULL,
[County] VARCHAR(50) NOT NULL,
[Postcode] VARCHAR(50) NOT NULL,
[Telephone] VARCHAR(50) NOT NULL,
[Mobile] VARCHAR(50) NULL,
[Email] VARCHAR(50) NOT NULL,
[Role] VARCHAR (50) NOT NULL,
[Qual1] VARCHAR (50) NOT NULL, 
[Qual1Date] DATETIME NULL,
[Qual2] VARCHAR (50) NOT NULL, 
[Qual2Date] DATETIME NULL,
[Qual3] VARCHAR (50) NOT NULL, 
[Qual3Date] DATETIME NULL,
[Qual4] VARCHAR (50) NOT NULL, 
[Qual4Date] DATETIME NULL,
[Qual5] VARCHAR (50) NOT NULL, 
[Qual5Date] DATETIME NULL,



CONSTRAINT [PK_Volunteers] Primary Key Clustered ([Volunteer ID] ASC)
);

CREATE PROC [dbo].[Add_Volunteer]

@Forename varchar (50),
@Surname varchar (50),
@DOB DateTime ,
@Address_Line_1 varchar (50),
@Address_Line_2 varchar (50),
@Town varchar (50),
@County varchar (50),
@Postcode varchar (50),
@Mobile varchar (50),
@Telephone varchar (50),
@Email varchar (50),
@Role varchar (50),
@Qual1 varchar (50),
@Qual1Date DateTime ,
@Qual2 varchar (50),
@Qual2Date DateTime ,
@Qual3 varchar (50),
@Qual3Date DateTime ,
@Qual4 varchar (50),
@Qual4Date DateTime ,
@Qual5 varchar (50),
@Qual5Date DateTime

AS
  INSERT INTO [dbo].[Volunteers](Forename, Surname, DOB, AddressLine1, AddressLine2, Town, County, Postcode, Telephone, Mobile, Email, Role, Qual1, Qual1Date, Qual2, Qual2Date, Qual3, Qual3Date, Qual4, Qual4Date, Qual5, Qual5Date)

  Values(@Forename, @Surname, @DOB, @Address_Line_1, @Address_Line_2, @Town, @County, @Postcode, @Telephone, @Mobile, @Email, @Role, @Qual1, @Qual1Date, @Qual2, @Qual2Date, @Qual3, @Qual3Date, @Qual4, @Qual4Date, @Qual5, @Qual5Date)