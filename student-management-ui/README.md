# 🎓 Student Management UI

This project is a React + Vite frontend for a student management system. It provides a simple administrative dashboard for logging in, viewing students, adding new records, editing existing ones, and deleting them through a REST API backend.

## Overview

The UI is built around a protected student list experience. Users first sign in through a login screen, and once authenticated they can manage student records from a dashboard layout that includes a top bar and sidebar.

## Key Features

- Login flow with token-based authentication
- Protected routes for authenticated users only
- Student listing with search, pagination, and page-size controls
- Add and edit student records through a modal form
- Delete confirmation before removing a student
- API error handling and loading states

## Tech Stack

- React 19
- Vite 8
- React Router DOM 7
- Formik + Yup
- Tailwind CSS
- React Icons
- ESLint

## Project Structure

```text
src/
├── api/
│   └── client.js
├── components/
│   └── layout/
│       ├── AppBar.jsx
│       ├── DashboardLayout.jsx
│       └── Sidebar.jsx
├── features/
│   ├── auth/
│   │   ├── AuthContext.jsx
│   │   ├── auth.api.js
│   │   ├── auth.schema.js
│   │   └── LoginPage.jsx
│   └── students/
│       ├── StudentFormModal.jsx
│       ├── StudentListPage.jsx
│       ├── student.api.js
│       └── student.schema.js
├── routes/
│   ├── AppRoutes.jsx
│   ├── ProtectedRoute.jsx
│   └── routePaths.js
├── App.jsx
├── App.css
├── index.css
└── main.jsx
```

## Routing

- /login: public login page
- /students: protected student management page
- /: redirects to /students

## Environment Configuration

Create a .env file in the project root and define the backend base URL:

```env
VITE_API_BASE_URL=http://localhost:5182
```

The frontend sends requests to endpoints such as:

- POST /api/Auth/login
- GET /api/students
- POST /api/students
- DELETE /api/students/:id

## Installation

```bash
npm install
```

## Run Locally

```bash
npm run dev
```

Then open http://localhost:5173 in your browser.

## Available Scripts

```bash
npm run dev     # start the Vite development server
npm run build   # build the production bundle
npm run preview # preview the production build locally
npm run lint    # run ESLint
```

## Notes

- The app expects a backend API to be running and reachable at the URL configured in VITE_API_BASE_URL.
- Authentication is handled with localStorage using a token and a simple user object.
- The student form uses Formik and Yup for validation.
