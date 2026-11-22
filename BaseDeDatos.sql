create database Inventario;

use Inventario;

create table Roles(
IdRol int identity(1, 1) primary key,
NombreRol varchar(50) not null
);

insert into Roles (NombreRol) values ('Admin');
insert into Roles (NombreRol) values ('Empleado1');

select* from Roles;

create table Usuarios (
IdUsuario int identity(1, 1) primary key, 
Usuario varchar(50) not null unique, 
Contrasena varchar(100) not null, 
IdRol int not null, 
constraint FK_Usuario_Rol foreign key (IdRol) references Roles(IdRol)
);

insert into Usuarios (
Usuario, Contrasena, IdRol) values (
'Admin', '12345', 1);
insert into Usuarios ( 
Usuario, Contrasena, IdRol) values (
'Empleado1', '67890', 2);

select * from Usuarios;

create table Categorias(
IdCategoria int identity(1, 1) primary key, 
Nombrecategoria varchar(100) not null
);

insert into Categorias (Nombrecategoria) values 
('Bebidas'),
('Galletas'),
('Granos'),
('Comida Animales'),
('Verduras'),
('Lacteos'),
('Carnes'),
('Jabones y detergentes');

select * from Categorias;

create table Proveedores(
Idproveedores Int Identity (1, 1) primary key, 
NombreProveedor varchar(20), 
Telefono varchar(20), 
Direccion varchar(150)
);

select * from Proveedores;


create table Productos (
IdProductos int identity(1, 1) primary key,
Codigo varchar(50) not null unique,
NombreProducto varchar(100) not null, 
Precio decimal(10, 2) not null, 
Cantidad int not null, 
IdCategoria int not null, 
IdProveedor int not null, 
constraint FK_producto_categoria foreign key (IdCategoria) references Categorias(IdCategoria),
constraint FK_Producto_Proveedor foreign key (Idproveedor) references Proveedores(IdProveedores)
);

select * from Productos;

create table Movimientos (
IdMovimiento int identity(1, 1) primary key, 
idProducto int not null, 
TipoMovimiento varchar(20) not null, -- 'Entrada' 0 'Salida'
Cantidad int not null, 
FechaMovimiento datetime default getdate(),
IdUsuario int not null, 
constraint FK_Movimiento_producto foreign key (Idproducto) references Productos(IdProductos),
constraint FK_Movimiento_Usuario foreign key (IdUsuario) references Usuarios(Idusuario)
);

select * from Movimientos;
select *from Roles;
select *from Usuarios;
select *from Categorias;
select *from Proveedores;
select *from Productos;