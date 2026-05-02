create table customers
(
	id serial primary key,
	fullName varchar(100) not null
)


create table orders
(
	id serial primary key,
	customerId int references customers(id),
	amount numeric(12,2) not null,
	createdAt timestamp not null default now()
)

