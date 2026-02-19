# Lab 7: Avalonia Import/Export System

## Description
Desktop application built with Avalonia UI and .NET 10 to demonstrate file persistence techniques using StreamWriter/StreamReader, LINQ, and MVVM architecture.

## Technologies
- .NET 10 SDK
- Avalonia UI Framework
- ReactiveUI (MVVM)

## Features
- **Export**: Saves ListBox items to a text file using StreamWriter.
- **Import**: Reads text files using StreamReader and processes data with LINQ.
- **Logging**: Centralized exception handling with persistent logs.

## Exception Strategy
All I/O operations are wrapped in try-catch blocks. Errors are caught, displayed to the user via UI, and recorded in `logs/app.log` with high-resolution timestamps.