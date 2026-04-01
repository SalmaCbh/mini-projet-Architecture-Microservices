CREATE DATABASE IF NOT EXISTS orders_db;
USE orders_db;
CREATE TABLE orders (
  id INT AUTO_INCREMENT PRIMARY KEY,
  product_id INT NOT NULL,
  product_name VARCHAR(100),
  quantity INT NOT NULL,
  unit_price DOUBLE,
  total_price DOUBLE,
  order_date DATETIME
);