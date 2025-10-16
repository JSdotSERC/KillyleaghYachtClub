USE [KillyleaghVolunteers]
GO

/****** Object:  StoredProcedure [dbo].[Add_Volunteer]    Script Date: 20/12/2022 14:41:55 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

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
GO


