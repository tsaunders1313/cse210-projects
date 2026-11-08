import time
import random

class Activity:
    def __init__(self, name, description):
        self._name = name
        self._description = description
        self._duration = 0

    def display_starting_message(self):
        print("\033[H\033[J", end="")
        print(f"Welcome to the {self._name}.\n")
        print(self._description)
        print()
        self._duration = int(input("How long, in seconds, would you like for your session? "))
        print("\033[H\033[J", end="")
        print("Get ready...")
        self.show_spinner(5)

    def display_ending_message(self):
        print()
        print("Well done!!")
        self.show_spinner(3)
        print(f"You have completed another {self._duration} seconds of the {self._name}.")
        self.show_spinner(5)

    def show_spinner(self, seconds):
        backslash_character = chr(92)
        animation_strings = ["|", "/", "-", backslash_character]
        end_time = time.time() + seconds
        i = 0
        while time.time() < end_time:
            s = animation_strings[i]
            print(s, end="", flush=True)
            time.sleep(0.25)
            print("\b \b", end="", flush=True)
            i = (i + 1) % len(animation_strings)

    def show_count_down(self, seconds):
        for i in range(seconds, 0, -1):
            print(i, end="", flush=True)
            time.sleep(1)
            print("\b \b", end="", flush=True)

class BreathingActivity(Activity):
    def __init__(self):
        super().__init__("Breathing Activity", "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing.")

    def run(self):
        self.display_starting_message()
        end_time = time.time() + self._duration
        while time.time() < end_time:
            print()
            print("Breathe in...", end="", flush=True)
            self.show_count_down(4)
            print()
            print("Now breathe out...", end="", flush=True)
            self.show_count_down(6)
            print()
        self.display_ending_message()

class ReflectionActivity(Activity):
    def __init__(self):
        super().__init__("Reflection Activity", "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.")
        self._prompts = [
            "Think of a time when you stood up for someone else.",
            "Think of a time when you did something really difficult.",
            "Think of a time when you helped someone in need.",
            "Think of a time when you did something truly selfless."
        ]
        self._questions = [
            "Why was this experience meaningful to you?",
            "Have you ever done anything like this before?",
            "How did you get started?",
            "How did you feel when it was complete?",
            "What made this time different than other times when you were not as successful?",
            "What is your favorite thing about this experience?",
            "What could you learn from this experience that applies to other situations?",
            "What did you learn about yourself through this experience?",
            "How can you keep this experience in mind in the future?"
        ]

    def run(self):
        self.display_starting_message()
        prompt = random.choice(self._prompts)
        print()
        print("Consider the following prompt:")
        print()
        print(f"--- {prompt} ---")
        print()
        input("When you have something in mind, press enter to continue.")
        print("Now ponder on each of the following questions as they relate to this experience.")
        print("You may begin in: ", end="", flush=True)
        self.show_count_down(5)
        print("\033[H\033[J", end="")
        
        end_time = time.time() + self._duration
        while time.time() < end_time:
            question = random.choice(self._questions)
            print(f"> {question} ", end="", flush=True)
            self.show_spinner(10)
            print()
        self.display_ending_message()

class ListingActivity(Activity):
    def __init__(self):
        super().__init__("Listing Activity", "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
        self._count = 0
        self._prompts = [
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Ghost this month?",
            "Who are some of your personal heroes."
        ]

    def run(self):
        self.display_starting_message()
        prompt = random.choice(self._prompts)
        print()
        print("List as many items as you can in response to the following prompt:")
        print(f"--- {prompt} ---")
        print("You may begin in: ", end="", flush=True)
        self.show_count_down(5)
        print()
        
        user_list = []
        end_time = time.time() + self._duration
        while time.time() < end_time:
            item = input("> ")
            if item:
                user_list.append(item)
        
        self._count = len(user_list)
        print(f"You listed {self._count} items!")
        self.display_ending_message()

def main():
    while True:
        print("\033[H\033[J", end="")
        print("Menu Options:")
        print("  1. Start breathing activity")
        print("  2. Start reflection activity")
        print("  3. Start listing activity")
        print("  4. Quit")
        choice = input("Select a choice from the menu: ")
        
        if choice == "1":
            activity = BreathingActivity()
            activity.run()
        elif choice == "2":
            activity = ReflectionActivity()
            activity.run()
        elif choice == "3":
            activity = ListingActivity()
            activity.run()
        elif choice == "4":
            break

if __name__ == "__main__":
    main()