import re
import os

# Update this to the path of your 155k line file
FILE_PATH = "Assembly-CSharp.cs" 

def analyze_monolith(path):
    if not os.path.exists(path):
        print(f"Error: {path} not found.")
        return

    # Patterns for C# structures
    class_pattern = re.compile(r'^(?:public|private|internal|protected|static|\s)*class\s+(\w+)')
    method_pattern = re.compile(r'^\s*(?:public|private|internal|protected|static|virtual|override)\s+[\w<>[\]]+\s+(\w+)\s*\(')

    classes = []
    current_class = None

    print(f"Analyzing {path}... this might take a second.")

    with open(path, 'r') as f:
        for i, line in enumerate(f, 1):
            # Look for class definitions
            class_match = class_pattern.search(line)
            if class_match:
                class_name = class_match.group(1)
                current_class = {"name": class_name, "line": i, "methods": 0}
                classes.append(current_class)
                continue

            # Look for method definitions if we are inside a class
            if current_class and method_pattern.search(line):
                current_class["methods"] += 1

    # Sort by number of methods to find the most important logic
    classes.sort(key=lambda x: x['methods'], reverse=True)

    print(f"\nAnalysis Complete. Found {len(classes)} classes.")
    print(f"{'Class Name':<30} | {'Start Line':<10} | {'Methods'}")
    print("-" * 55)

    for c in classes[:50]:  # Show top 50 biggest classes
        print(f"{c['name']:<30} | {c['line']:<10} | {c['methods']}")

if __name__ == "__main__":
    analyze_monolith(FILE_PATH)
