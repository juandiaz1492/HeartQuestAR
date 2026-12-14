# ❤️ HeartQuest AR

HeartQuest AR is an educational augmented reality application designed to help healthcare students learn human heart anatomy through interactive 3D exploration and educational minigames.

Developed using **Unity 6, AR Foundation and ARKit**, the application allows users to place a detailed 3D anatomical heart in their real environment, explore its structures and reinforce their knowledge through interactive learning experiences.

The project focuses on making anatomical education more engaging by combining augmented reality, 3D interaction and game-based learning.

## 📚 Project Documentation

- [HeartQuest AR - Project Definition](https://docs.google.com/document/d/1toJYPvPvYA_CUmagfrvKMdOD5AHEVwTVCjpTfPQf4Zg/edit?usp=sharing)
- [Topic 5 - Main Modules](https://docs.google.com/document/d/1rI_2pAvO_TWKQhZ-0D_Oxg35BAAwkJGP-X3rJdepFjg/edit?usp=sharing)

---

## 📅 Week 8 - Initial Minigame Development

During Week 8, we developed three initial minigame prototypes to explore different approaches to learning human heart anatomy.

### 🫀 Explore Heart - AR Exploration

An augmented reality experience that allows users to place and explore a detailed 3D anatomical heart in their real environment.

**Implemented features:**
- AR heart placement on detected horizontal surfaces.
- Locking and unlocking the heart's position.
- Interactive rotation.
- Selection of individual anatomical structures.
- Educational information cards.
- Successful testing on a real iPhone.

🎥 **[Watch Explore Heart - Week 8 Demo](videos/ExploreHeart_Week8.mp4)**

### 🧠 Heart Memory - Memory Minigame

A memory-based educational activity designed to reinforce anatomical knowledge.

**Implemented features:**
- Interactive memory cards.
- Matching anatomical structures with their functions.
- Tracking of attempts and successful matches.
- Educational feedback.

🎥 **[Watch Heart Memory - Week 8 Demo](videos/HeartMemory_Week8.mp4)**

### ❓ Heart Quiz – Initial Quiz Prototype

An initial quiz-based activity for reviewing knowledge of heart anatomy.

**Implemented features:**
- Interactive anatomy questions.
- Answer selection and validation.
- Educational feedback.
- Basic quiz gameplay mechanics.

🎥 **[Watch Heart Quiz - Week 8 Demo](videos/HeartQuiz_Week8.mp4)**

### Week 8 Summary

Three initial minigame prototypes were developed, establishing the foundation for the application and allowing us to evaluate different educational interaction approaches.

---

## 📅 Week 9 - AR Quiz Development and Application Integration

During Week 9, development focused on expanding AR-based gameplay, improving the user experience and integrating the application's main navigation system.

We also reviewed the existing prototypes to prioritize meaningful AR interactions over full-screen 2D gameplay.

### 🎯 Quiz Challenge – Interactive AR Anatomy Quiz

A new augmented reality minigame was developed, allowing users to answer anatomy questions by selecting structures directly on a 3D heart placed in their physical environment.

**Implemented features:**
- Ten randomized anatomy questions per session.
- Direct selection of anatomical structures on the AR heart.
- Study Mode to lock the heart and begin the quiz.
- Interactive heart rotation.
- One point awarded for correct first-attempt answers.
- Unlimited retries until the correct answer is identified.
- Yellow visual highlighting after three incorrect attempts.
- Manual Hide/Show Ventricular Wall functionality to explore internal heart structures.
- Real-time score and question progression.
- Final score display.
- Successful testing on a physical iPhone.

The minigame emphasizes learning through interaction, allowing users to identify each anatomical structure before continuing.

🎥 **[Watch Quiz Challenge - Week 9 Demo](videos/QuizChallenge_Week9.mp4)**

### 🏠 Main Menu and Navigation

The application's main menu was integrated and adapted for vertical smartphone screens.

**Implemented features:**
- HeartQuest AR main menu.
- Navigation to Explore Heart.
- Navigation to Quiz Challenge.
- Return-to-menu functionality in both AR minigames.
- Updated scene management and iOS build configuration.
- Preservation of existing minigame prototypes for future integration.

The application now provides a connected experience between the main menu and the two functional AR minigames.

🎥 **[Watch Main Menu and Navigation - Week 9 Demo](videos/Navigation_Week9.mp4)**

### Week 9 Summary

By the end of Week 9, HeartQuest AR includes two functional AR learning experiences, an integrated main menu and working navigation between scenes.

The updated application has been tested on a real iPhone, including returning to and re-entering AR minigames successfully.

The project has progressed from individual prototypes towards a unified educational augmented reality application.

---

## 📅 Week 10 - Heart Memory AR Development and Mobile Testing

During Week 10, development focused on transforming the initial Heart Memory prototype into a fully interactive augmented reality memory game, allowing users to play directly on real horizontal surfaces.

The minigame was implemented using Unity, AR Foundation and ARKit, and successfully tested on a physical iPhone.

### 🧠 Heart Memory - Interactive AR Memory Game

Heart Memory is an augmented reality educational minigame in which users match anatomical structures of the human heart with their corresponding functions using cards placed in their real environment.

**Implemented features:**
- Real-time horizontal plane detection using AR Foundation and ARKit.
- AR surface classification to identify tables for card placement.
- Touch interaction to select a detected surface and spawn the memory cards.
- Invisible plane visualization to avoid obstructing the real-world view.
- Automatic placement and orientation of the card board in the AR environment.
- A vertical 3 × 4 card layout containing 12 cards and 6 matching pairs.
- Increased card size and spacing for improved readability on smartphone screens.
- Randomized card positions in each game session.
- Interactive card flipping and matching mechanics.
- Matching anatomical structures with their physiological functions, including the aorta, pulmonary artery, atria and ventricles.
- Automatic hiding of unmatched cards.
- Real-time tracking of elapsed time, attempts and successfully matched pairs.
- Victory screen displaying the final game statistics.
- Restart and return-to-menu functionality.

The game places the cards directly on detected real-world surfaces, creating an interactive learning experience that combines physical surroundings with educational gameplay.

🎥 **[Watch Heart Memory AR - Week 10 Demo](videos/HeartMemory_Week10.mp4)**

### Week 10 Summary

By the end of Week 10, Heart Memory has evolved from an initial memory-game prototype into a functional AR educational minigame.

The game supports real-world surface detection, interactive card placement, a vertical 3 × 4 memory layout and complete matching-game mechanics.

Successful testing on a physical iPhone demonstrated the card placement, interaction and matching functionality in a real environment.

This development represents another step towards completing HeartQuest AR as an integrated educational application combining anatomical exploration, quizzes and augmented reality minigames.

---

## 📅 Week 11 - HoloLens Development and Deployment Preparation

During Week 11, development focused on preparing HeartQuest AR for testing on Microsoft HoloLens devices and configuring the Universal Windows Platform (UWP) build pipeline.

The goal was to extend the application's augmented reality experience beyond smartphones and prepare it for mixed reality headsets.

### 🥽 HoloLens - UWP Build Preparation

**Work completed:**

- Configured Universal Windows Platform (UWP) as the target platform in Unity.
- Selected ARM64 as the target architecture.
- Reviewed XR Plug-in Management and OpenXR configuration.
- Enabled the relevant Windows XR settings and reviewed project validation warnings.
- Configured Visual Studio 2022 Community for the generated UWP solution.
- Selected the HoloLens device as the deployment target in Visual Studio.
- Reviewed the required Windows SDK and Visual Studio build components.
- Implemented BloodFlow videogame to try to test in HoloLens.

🎥 **[Watch BloodFlow Development - Week 11 Demo](videos/BloodFlow_Week11.mp4)**

### Week 11 Summary

Week 11 established the initial UWP and OpenXR configuration needed to prepare HeartQuest AR for HoloLens.

The project has progressed from smartphone-based AR experiences towards mixed reality deployment. The next step is to validate its interaction on the physical headset.

---
