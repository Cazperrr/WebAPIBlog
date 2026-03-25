# WebAPIBlog
A RESTful Web API built with ASP.NET Core
that provides full CRUD functionality for a blog system. 
This project demonstrates how to build and structure a scalable
backend API with database integration and interactive documentation using Swagger.

## Features
* Create, Read, Update, and Delete (CRUD) operations for blog posts
* Entity Framework Core for database management
* RESTful API design
* Swagger integration for API documentation and testing
* Clean and structured architecture

## Tech Stack
* C#
* ASP.NET Core
* Entity Framework Core
* SQL Server
* Swagger

## Installation & Setup
1. Clone the repository

```bash
git clone https://github.com/Cazperrr/WebAPIBlog.git
cd WebAPIBlog
```

2. Install dependencies
```bash
dotnet restore
```

3. Run the project
```bash
dotnet run
```

## API Endpoints

#### Authentication
* `POST /api/Auth/login` - Login and receive an id token
* `POST /api/Auth/register` - Register a new user

#### BlogCategory
* `GET /api/BlogCategory` - Get all blog categories

#### BlogComment
* `GET /api/BlogComment/post{postId}` - Get all comments for a specific blog post
* `POST /api/BlogComment` - Add a comment to a specific blog post
* `DELETE /api/BlogComment/remove/{id}` - Delete a comment by its ID

#### BlogPost
* `GET /api/BlogPost` - Get all blog posts
* `POST /api/BlogPost` - Create a new blog post
* `GET /api/BlogPost/id` - Get a specific blog post by ID
* `GET /api/BlogPost/search` - Search for blog posts by title or category
* `PUT /api/BlogPost/update/{id}` - Update a specific blog post by ID
* `DELETE /api/BlogPost/remove/{id}` - Delete a specific blog post by ID

#### User
* `PUT /api/User/update/{id}` - Update user information by ID
* `DELETE /api/User/delete/{id}` - Delete a user by ID

## What I Learned
* Building RESTful APIs using ASP.NET Core
* Working with databases and Entity Framework
* Structuring backend projects for scalability
* Using Swagger for API documentation and testing
* Handling HTTP requests and responses properly

## Future Improvements
* Authentication and authorization with JWT
* Deployment to cloud platforms like Azure or AWS

## Author
Cazperrr - [GitHub](https://github.com/Cazperrr)