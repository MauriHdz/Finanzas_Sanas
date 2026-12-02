CREATE DATABASE FinanzasSanas;

USE  FinanzasSanas;

create table Usuarios(
Id int identity(1,1) not null,
Nombre varchar(50) not null,
Correo varchar(100) not null,
Contrasena varchar(255) not null,
FechaCreacion datetime2(7) not null constraint DF_Usuarios_FechaCreacion default (getdate()),
constraint PK_Usuarios primary key clustered (id asc),
constraint UQ_Usuarios_Correo unique nonclustered (correo asc)
);

create table Categorias(
Id int identity(1,1) not null,
Nombre varchar(50) not null,
Tipo varchar(30) not null,
FechaCreacion datetime2(7) not null constraint DF_Categorias_FechaCreacion default (getdate()),
constraint PK_Categorias primary key clustered (id asc)
);

create table Deudas (
Id int identity(1,1) not null,
Acreedor varchar(100) not null,
SaldoPendiente decimal(18,2) not null,
TasaInteresAnual decimal(18,2) not null,
PagoMinimoMensual decimal(18,2) not null,
UsuarioId int not null,
FechaCreacion datetime2(7) not null constraint DF_Deudas_FechaCreacion default (getdate()),
constraint PK_Deudas primary key clustered (id asc),
constraint FK_Deudas_Usuarios_UsuarioID foreign key (UsuarioId)
references Usuarios (Id) on delete cascade
);

create table Transacciones (
Id int identity(1,1) not null,
Monto decimal(18,2) not null,
Descripcion varchar(255) not null,
FechaMovimiento datetime2(7) not null,
UsuarioId int not null,
CategoriaId int not null,
Discriminator varchar(21) not null,
MetaObjetivo decimal(18,2) null,
GastoFijo bit null,
FuenteIngreso varchar(80) null,
FechaCreacion datetime2(7) not null constraint DF_Transacciones_FechaCreacion  default (getdate()),
constraint PK_Transacciones primary key clustered (Id asc),
constraint FK_Transacciones_Usuarios_UsuarioId foreign key (UsuarioId)
references Usuarios(Id) on delete cascade, 
constraint FK_Transacciones_Categorias_CategoriaID foreign key (CategoriaId)
references Categorias(Id) on delete no action
);





USE FinanzasSanas;
GO


INSERT INTO Categorias (Nombre, Tipo) VALUES
('Nómina / Sueldo', 'Ingreso'),
('Honorarios / Freelance', 'Ingreso'),
('Ventas', 'Ingreso'),
('Bonos / Comisiones', 'Ingreso'),
('Otros Ingresos', 'Ingreso'),

('Alimentación y Súper', 'Gasto'),
('Vivienda y Renta', 'Gasto'),
('Servicios (Luz, Agua, Internet)', 'Gasto'),
('Transporte y Gasolina', 'Gasto'),
('Salud y Farmacia', 'Gasto'),
('Educación', 'Gasto'),
('Entretenimiento', 'Gasto'),
('Pago de Deudas', 'Gasto'),
('Otros Gastos', 'Gasto'),

('Fondo de Emergencia', 'Ahorro'),
('Ahorro General', 'Ahorro'),
('Meta Personal / Viajes', 'Ahorro'),
('Inversión', 'Ahorro');
GO