# Mini-Projet — Architecture Microservices
## Plateforme de gestion de commandes distribuée

---

## Architecture

Le système est composé de deux microservices indépendants qui communiquent via HTTP REST :
```
Client (Postman / Navigateur)
        |
        v
+---------------------------+
|   Service Commandes       |
|   ASP.NET Core 8 API      |
|   Port : 5000             |
|   MySQL : orders_db       |
+----------+----------------+
           |
           | HTTP REST
           v
+---------------------------+
|   Service Catalogue       |
|   Spring Boot 3.x API     |
|   Port : 8080             |
|   MySQL : catalog_db      |
+---------------------------+
```

---

## Schéma de base de données

### catalog_db — Table `products`
| Colonne     | Type         | Description          |
|-------------|--------------|----------------------|
| id          | BIGINT PK AI | Identifiant unique   |
| name        | VARCHAR(100) | Nom du produit       |
| description | TEXT         | Description          |
| price       | DOUBLE       | Prix unitaire        |
| stock       | INT          | Quantité en stock    |

### orders_db — Table `orders`
| Colonne      | Type         | Description              |
|--------------|--------------|--------------------------|
| id           | INT PK AI    | Identifiant unique       |
| product_id   | INT          | ID du produit commandé   |
| product_name | VARCHAR(100) | Nom du produit           |
| quantity     | INT          | Quantité commandée       |
| unit_price   | DOUBLE       | Prix unitaire au moment de la commande |
| total_price  | DOUBLE       | Prix total (qty * price) |
| order_date   | DATETIME     | Date de la commande      |

---

## Endpoints

### Service Catalogue — http://localhost:8080

| Méthode | Endpoint                    | Description             |
|---------|-----------------------------|-------------------------|
| POST    | /api/products               | Ajouter un produit      |
| GET     | /api/products               | Lister tous les produits|
| GET     | /api/products/{id}          | Obtenir un produit par ID|
| PUT     | /api/products/{id}/stock    | Mettre à jour le stock  |
| DELETE  | /api/products/{id}          | Supprimer un produit    |

### Service Commandes — http://localhost:5000

| Méthode | Endpoint        | Description                |
|---------|-----------------|----------------------------|
| POST    | /api/orders     | Créer une commande         |
| GET     | /api/orders     | Lister toutes les commandes|
| GET     | /api/orders/{id}| Obtenir une commande par ID|

---

## Instructions de lancement

### Prérequis
- Java 17+
- .NET 8 SDK
- MySQL 8
- Maven

### 1. Base de données
```bash
mysql -u root -p < database/catalog_db.sql
mysql -u root -p < database/orders_db.sql
```

### 2. Service Catalogue (Spring Boot) — à lancer EN PREMIER
```bash
cd catalog-service/jpa-test
mvn spring-boot:run
```
Le service démarre sur http://localhost:8080

### 3. Service Commandes (ASP.NET Core)
```bash
cd order-service/restAPI-test
dotnet run
```
Le service démarre sur http://localhost:5000

---

## Exemples de requêtes

### Ajouter un produit
```
POST http://localhost:8080/api/products
Content-Type: application/json

{
  "name": "Laptop Dell",
  "description": "Laptop i7 16GB RAM",
  "price": 1200,
  "stock": 15
}
```

### Créer une commande
```
POST http://localhost:5000/api/orders
Content-Type: application/json

{
  "productId": 1,
  "quantity": 2
}
```

### Erreurs possibles
- `404 NOT FOUND` — Produit inexistant
- `400 BAD REQUEST` — Stock insuffisant
- `503 SERVICE UNAVAILABLE` — Service Catalogue inaccessible
