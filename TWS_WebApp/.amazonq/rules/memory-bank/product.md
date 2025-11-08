# Product Overview

## Project Purpose
TWS (The Wireless Stories) Web Application is a content management and delivery platform for a radio storytelling service. It enables administrators to manage story archives, schedule broadcasts, and provides public access to a searchable story archive with audio playback capabilities.

## Key Features

### Public-Facing Features
- **Story Archive**: Searchable and filterable archive of published stories with pagination
- **Theme-Based Navigation**: Browse stories by themes (General, Time Period, Character types)
- **Series Support**: Stories organized into series with proper ordering and finale indicators
- **Audio Playback**: Integrated audio player for story listening
- **Broadcast History**: View historical broadcast dates and repeat information
- **Responsive Design**: Bootstrap 5-based responsive interface for all devices

### Administrative Features
- **Story Management**: Full CRUD operations for stories with rich text editor
- **Theme Management**: Create, edit, and manage story themes with type categorization
- **Series Management**: Organize stories into series with ordering
- **Scheduled Publishing**: Schedule stories for future publication with automated publishing
- **File Upload System**: Secure image and audio file upload with validation
- **Image Cropping**: Built-in image cropping tool for story thumbnails
- **Audit Logging**: Comprehensive audit trail for all administrative actions
- **User Management**: ASP.NET Core Identity-based authentication and authorization

### Background Services
- **Broadcast Scheduler**: Automatically publishes scheduled stories at specified times
- **Audit Retention**: Automated cleanup of audit logs older than 90 days
- **Request Correlation**: Tracks requests across the application for debugging

## Target Users

### Public Users
- Radio listeners seeking story archives
- Researchers exploring story themes and series
- General audience browsing historical broadcasts

### Administrative Users
- Content managers uploading and organizing stories
- Broadcast schedulers planning future publications
- System administrators monitoring audit logs and user activity

## Use Cases

### Content Publishing Workflow
1. Admin uploads story with audio file and cover image
2. Admin crops image to appropriate dimensions
3. Admin assigns themes and series information
4. Admin schedules story for future broadcast or publishes immediately
5. Background service automatically publishes at scheduled time
6. Public users can access story in archive with search and filtering

### Archive Exploration
1. Public user visits archive page
2. User filters by themes or searches by keyword
3. User views story details with synopsis and metadata
4. User plays audio directly in browser
5. User explores related stories in same series or themes

### Administrative Monitoring
1. Admin reviews audit logs for user activity
2. Admin tracks story creation and modification history
3. Admin monitors scheduled broadcasts
4. System automatically maintains audit retention policy
