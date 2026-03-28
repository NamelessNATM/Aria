import re
import os

# CONFIGURATION
INPUT_FILE = "Assembly-CSharp.cs"  # Ensure this matches your filename
OUTPUT_DIR = "PlagueInc_Source_Split"

def split_monolith():
    if not os.path.exists(INPUT_FILE):
        print(f"Error: {INPUT_FILE} not found.")
        return

    if not os.path.exists(OUTPUT_DIR):
        os.makedirs(OUTPUT_DIR)

    # Pattern to find the start of a class, struct, or enum
    # This captures the name of the class for the filename
    header_pattern = re.compile(r'^(?:public|private|internal|protected|static|\s)*(class|struct|enum)\s+(\w+)')

    current_file = None
    file_count = 0

    print(f"Surgery in progress... splitting {INPUT_FILE}")

    with open(INPUT_FILE, 'r') as monolith:
        for line in monolith:
            match = header_pattern.search(line)
            
            if match:
                # Close the previous file if one was open
                if current_file:
                    current_file.close()

                # Get the name for the new file (e.g., Disease.cs)
                type_name = match.group(2)
                file_path = os.path.join(OUTPUT_DIR, f"{type_name}.cs")
                
                # Handle duplicate class names by appending a number
                if os.path.exists(file_path):
                    file_path = os.path.join(OUTPUT_DIR, f"{type_name}_{file_count}.cs")

                current_file = open(file_path, 'w')
                file_count += 1
                
                # Add a header comment to the new file
                current_file.write(f"// Extracted from Monolith\n")

            if current_file:
                current_file.write(line)

    if current_file:
        current_file.close()

    print(f"Done! Created {file_count} individual files in '{OUTPUT_DIR}'.")

if __name__ == "__main__":
    split_monolith()
