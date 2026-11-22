import os

class Goal:
    def __init__(self, name: str, description: str, points: int):
        self._name = name
        self._description = description
        self._points = int(points)

    def get_name(self) -> str:
        return self._name

    def record_event(self) -> int:
        """Overridden by derived classes to return points earned."""
        raise NotImplementedError("Subclasses must implement record_event")

    def is_complete(self) -> bool:
        """Overridden by derived classes to indicate completion status."""
        raise NotImplementedError("Subclasses must implement is_complete")

    def get_details_string(self) -> str:
        checkbox = "[X]" if self.is_complete() else "[ ]"
        return f"{checkbox} {self._name} ({self._description})"

    def get_string_representation(self) -> str:
        """Overridden by derived classes for saving to a file."""
        raise NotImplementedError("Subclasses must implement get_string_representation")


class SimpleGoal(Goal):
    def __init__(self, name: str, description: str, points: int, is_complete: bool = False):
        super().__init__(name, description, points)
        self._is_complete = is_complete

    def record_event(self) -> int:
        if not self._is_complete:
            self._is_complete = True
            return self._points
        print("This goal has already been completed.")
        return 0

    def is_complete(self) -> bool:
        return self._is_complete

    def get_string_representation(self) -> str:
        return f"SimpleGoal:{self._name}|{self._description}|{self._points}|{self._is_complete}"


class EternalGoal(Goal):
    def __init__(self, name: str, description: str, points: int):
        super().__init__(name, description, points)

    def record_event(self) -> int:
        return self._points

    def is_complete(self) -> bool:
        return False  # Eternal goals are never finished

    def get_string_representation(self) -> str:
        return f"EternalGoal:{self._name}|{self._description}|{self._points}"


class ChecklistGoal(Goal):
    def __init__(self, name: str, description: str, points: int, target: int, bonus: int, amount_completed: int = 0):
        super().__init__(name, description, points)
        self._target = int(target)
        self._bonus = int(bonus)
        self._amount_completed = int(amount_completed)

    def record_event(self) -> int:
        if self.is_complete():
            print("This checklist goal has already reached its target.")
            return 0

        self._amount_completed += 1
        earned = self._points
        if self._amount_completed == self._target:
            earned += self._bonus
            print(f"Bonus achieved! You earned an extra {self._bonus} points!")
        return earned

    def is_complete(self) -> bool:
        return self._amount_completed >= self._target

    def get_details_string(self) -> str:
        base_details = super().get_details_string()
        return f"{base_details} -- Currently completed: {self._amount_completed}/{self._target}"

    def get_string_representation(self) -> str:
        return (
            f"ChecklistGoal:{self._name}|{self._description}|{self._points}|"
            f"{self._bonus}|{self._target}|{self._amount_completed}"
        )


class GoalManager:
    def __init__(self):
        self._goals: list[Goal] = []
        self._score: int = 0

    def start(self):
        while True:
            self.display_player_info()
            print("\nMenu Options:")
            print("  1. Create New Goal")
            print("  2. List Goals")
            print("  3. Save Goals")
            print("  4. Load Goals")
            print("  5. Record Event")
            print("  6. Quit")

            choice = input("Select a choice from the menu: ").strip()

            if choice == "1":
                self.create_goal()
            elif choice == "2":
                self.list_goal_details()
            elif choice == "3":
                self.save_goals()
            elif choice == "4":
                self.load_goals()
            elif choice == "5":
                self.record_event()
            elif choice == "6":
                print("Goodbye!")
                break
            else:
                print("Invalid option. Please choose 1-6.")

    def display_player_info(self):
        level = (self._score // 1000) + 1
        print(f"\nYou have {self._score} points. (Level {level} Disciple)")

    def list_goal_names(self):
        print("\nThe goals are:")
        for i, goal in enumerate(self._goals, start=1):
            print(f"  {i}. {goal.get_name()}")

    def list_goal_details(self):
        if not self._goals:
            print("\nNo goals created yet.")
            return
        print("\nThe goals are:")
        for i, goal in enumerate(self._goals, start=1):
            print(f"  {i}. {goal.get_details_string()}")

    def create_goal(self):
        print("\nThe types of Goals are:")
        print("  1. Simple Goal")
        print("  2. Eternal Goal")
        print("  3. Checklist Goal")
        goal_type = input("Which type of goal would you like to create? ").strip()

        name = input("What is the name of your goal? ")
        description = input("What is a short description of it? ")
        points = int(input("What is the amount of points associated with this goal? "))

        if goal_type == "1":
            self._goals.append(SimpleGoal(name, description, points))
        elif goal_type == "2":
            self._goals.append(EternalGoal(name, description, points))
        elif goal_type == "3":
            target = int(input("How many times does this goal need to be accomplished for a bonus? "))
            bonus = int(input("What is the bonus for accomplishing it that many times? "))
            self._goals.append(ChecklistGoal(name, description, points, target, bonus))
        else:
            print("Invalid goal type.")

    def record_event(self):
        if not self._goals:
            print("\nNo goals available to record.")
            return

        self.list_goal_names()
        try:
            choice = int(input("Which goal did you accomplish? ")) - 1
            if 0 <= choice < len(self._goals):
                points_earned = self._goals[choice].record_event()
                self._score += points_earned
                print(f"Congratulations! You have earned {points_earned} points!")
                print(f"You now have {self._score} points.")
            else:
                print("Invalid goal number.")
        except ValueError:
            print("Please enter a valid number.")

    def save_goals(self):
        filename = input("What is the filename for the goal file? ").strip()
        with open(filename, "w", encoding="utf-8") as file:
            file.write(f"{self._score}\n")
            for goal in self._goals:
                file.write(f"{goal.get_string_representation()}\n")
        print("Goals saved successfully.")

    def load_goals(self):
        filename = input("What is the filename for the goal file? ").strip()
        if not os.path.exists(filename):
            print("File not found.")
            return

        self._goals.clear()
        with open(filename, "r", encoding="utf-8") as file:
            lines = [line.strip() for line in file if line.strip()]

        if not lines:
            return

        self._score = int(lines[0])
        for line in lines[1:]:
            goal_type, data = line.split(":", 1)
            parts = data.split("|")

            if goal_type == "SimpleGoal":
                name, desc, pts, complete = parts
                self._goals.append(SimpleGoal(name, desc, int(pts), complete == "True"))
            elif goal_type == "EternalGoal":
                name, desc, pts = parts
                self._goals.append(EternalGoal(name, desc, int(pts)))
            elif goal_type == "ChecklistGoal":
                name, desc, pts, bonus, target, completed = parts
                self._goals.append(
                    ChecklistGoal(name, desc, int(pts), int(target), int(bonus), int(completed))
                )
        print("Goals loaded successfully.")


if __name__ == "__main__":
    manager = GoalManager()
    manager.start()
