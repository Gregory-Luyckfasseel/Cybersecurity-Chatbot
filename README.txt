This cybersecurity chatbot is a Windows Forms application built in C# that promotes cybersecurity awareness through interactive learning. It includes:

A smart chatbot assistant with natural language task handling

A built-in cybersecurity quiz game

Task reminder functionality

An activity log to track user actions

This application demonstrates real-world implementation of UI/UX, string manipulation, and basic NLP techniques.

Features

Chatbot with Keyword Detection

Understands commands like:

"remind me to change my password tomorrow"

"add a task to enable two-factor authentication"

Identifies topics like phishing, malware, spoofing, password safety, and safe browsing

Task Reminders

Create tasks with or without reminder dates

Recognizes dates in natural language: "tomorrow", "in 3 days", etc.

Stores tasks with descriptions and optional reminders

Cybersecurity Mini-Quiz

10-question quiz with multiple-choice and true/false formats

Immediate feedback and explanations

Score tracking and summary feedback

Activity Log

Records recent user actions:

Tasks added/updated

Reminders set

Quiz activity

Displays latest 10 actions using: "show activity log"

Welcome Audio
Plays a greeting audio when launched (using NAudio)

Technologies Used
Technology              Purpose

C# (.NET)	        Core application logic and GUI

WinForms	        GUI framework for chatbot interface

NAudio	                Audio playback support

.NET Collections	Lists, HashSets, and Dictionaries to manage data

Basic NLP	        Keyword detection and sentence parsing

Sample Interaction:

User: remind me to change my password tomorrow

Bot: Task added: "change my password". I’ll remind you in 1 day(s).

User: start quiz

Bot: Question 1: What should you do if you receive an email asking for your password?
1) Reply with your password
2) Delete the email
3) Report the email as phishing
4) Ignore it

User: 3

Bot: Correct! Reporting phishing emails helps prevent scams.

User: show activity log

Bot:
- 27/06/2025 14:15: Task added: "change my password" (Reminder set for 1 day(s)).
- 27/06/2025 14:16: Quiz started.

Educational Objectives

This project helps people: Understand cybersecurity risks, practice identifying common threats, learn password best practices and safe browsing habits


