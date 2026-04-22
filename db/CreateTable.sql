CREATE TABLE Empresa (    
IdEmpresa INTEGER PRIMARY KEY AUTOINCREMENT,    
NombreEmpresa NVARCHAR(150) NOT NULL,    
RutEmpresa NVARCHAR(20) NOT NULL,    
Estado NVARCHAR(20) NOT NULL);


CREATE TABLE Sucursal (    
IdSucursal INTEGER PRIMARY KEY AUTOINCREMENT,    
IdEmpresa INT NOT NULL,    
NombreSucursal NVARCHAR(150) NOT NULL,    
Ciudad NVARCHAR(100) NOT NULL,    
InformacionAdicional NVARCHAR(1000) NULL,    
CONSTRAINT FK_Sucursal_Empresa FOREIGN KEY (IdEmpresa) REFERENCES Empresa(IdEmpresa)        
ON UPDATE NO ACTION        
ON DELETE NO ACTION);


INSERT INTO "main"."Sucursal"
("IdEmpresa", "NombreSucursal", "Ciudad", "InformacionAdicional")
VALUES (5, 'Valdivia', 'Validivia', '{json}');