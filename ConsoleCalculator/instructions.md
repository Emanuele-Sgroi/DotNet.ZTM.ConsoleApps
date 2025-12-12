# Project: Building a Console-Based Calculator

## Overview

This is the final project of this module.  
The goal is to implement a **working console-based calculator** as a **C# application running on the .NET platform**.

Please don’t stress about finding the “best” solution possible — that is **not** the objective.

The purpose of this project is to help you verify that you understand and can apply the **basic building blocks of the C# programming language** to build a functional console application.

---

## Required Features

The following features should be implemented:

- Ask the user for **two numbers** and a **calculation method**
- Supported calculation methods:
    - Addition
    - Subtraction
    - Multiplication
    - Division
- After the user enters the required information:
    - Calculate the result
    - Print the result to the console
- After displaying the result:
    - Ask the user if they want to perform another calculation
    - The program should only end when the user decides to stop

---

## Optional Features

- Implement additional operations, such as:
    - Modulo
    - Any other operation you would like to add

---

## Hints

Try to solve the challenge **without reading the hints first**.  
If you get stuck, read one hint at a time and continue working on your solution.

It’s completely fine to look at the hints early, but you may feel more satisfied if you manage to solve the problem without them.

### Suggested Approach

- Print a **menu** that allows the user to select the calculation method
- Use a **do-while loop** to repeatedly show the menu
- Use a condition to allow the user to exit the program
- Offer **numbered menu options** to simplify input parsing
- Use a **switch statement** to handle the selected calculation method
- Use multiple `Console.ReadLine()` calls to collect input step by step:
    1. Calculation type
    2. First number
    3. Second number

---

## Getting Help

If you are stuck:
- Look for solutions online and practice describing your problem clearly
- Ask for feedback from fellow students on Discord
- Rewatch the lessons related to this module within the course
