# 🎭 Meme Creator

A full-stack web application for creating memes with custom text overlays, built with .NET Core, React, and SQL Server, containerized with Docker.

## 🛠️ Technology Stack

- **Backend:** .NET Core 8.0 Web API
- **Frontend:** React 18 with backend image processing
- **Database:** SQL Server 2022
- **Image Processing:** SixLabors.ImageSharp
- **Containerization:** Docker & Docker Compose

## 🚀 Deployment

### Prerequisites
- Docker Desktop installed and running

### Running with Docker

1. **Start all services:**
   ```bash
   docker-compose up --build
   ```

2. **Access the application:**
   - Frontend: http://localhost:3000
   - Backend API: http://localhost:5000
   - API Documentation: http://localhost:5000/swagger

## 📚 API Endpoints

- **POST** `/api/meme/preview` - Generate preview image with text overlay
- **POST** `/api/meme/generate` - Generate final meme image
- **GET** `/api/config` - Get all saved configurations
- **POST** `/api/config` - Save new configuration
- **PUT** `/api/config/{id}` - Update existing configuration
- **DELETE** `/api/config/{id}` - Delete configuration

## 🔤 Features

- **Image Processing:** Backend image processing with SixLabors.ImageSharp
- **Live Preview:** Real-time preview with configurable scaling (5% default)
- **Text Overlay:** Custom fonts, colors, stroke effects, and text wrapping
- **Watermark Support:** Optional watermark with position control
- **Configuration Management:** Save and load meme configurations
- **Font Support:** 9 available fonts (Liberation Sans, DejaVu Sans, FreeSans, etc.)



## 🏗️ Architecture

- **Backend:** .NET Core 8.0 Web API with Entity Framework Core
- **Frontend:** React 18 SPA with component-based architecture
- **Database:** SQL Server 2022 with automatic migrations
- **Containerization:** Docker Compose with 3 services (sqlserver, backend, frontend)
- **Image Processing:** SixLabors.ImageSharp for server-side image manipulation


## 📄 License

This project is developed as part of a technical evaluation and is for demonstration purposes.

