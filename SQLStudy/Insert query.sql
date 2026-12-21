USE CompanyDB;
GO

INSERT INTO dbo.DEPT (DEPT_ID, DEPT_NAME, DEPT_LOCATION)
VALUES
(3, 'Development', 'Pune'),
(4, 'Admin', 'Mumbai');

INSERT INTO dbo.EMPLOYEE (EMP_ID, EMP_NAME, DEPT_ID)
VALUES
(101, 'Kiran', 3),
(102, 'Payal', 2);