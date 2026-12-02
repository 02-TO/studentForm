# Campus Case Report Form  

# Save and retrieve records using a text file  

# Collect Faculty Member information  

import datetime
import mysql.connector 
from datetime import datetime

student_name = input("Student Name: ")  
student_number = input("Student Number: ")  
student_email = input("Student Email: ")  

while "@mytru.ca" not in student_email: 

    student_email = input("Enter a valid TRU email: ") 

faculty_name = input("Faculty Member Name: ")  
faculty_date = input("Date (yyyy-mm-dd): ")  

try:  

    date_object = datetime.strptime(faculty_date, "%Y/%mte/%d").date() 

except ValueError: 

    print("Error: Please use the exact format yyyy-mm-dd") 


course = input("Course Name and Number: ")  
assignment = input("Assignment Number or Exam: ")  
department = input("Department: ")  
term = input("Term or Semester: ")  
violation = input("Description of Violation: ")  
sanction = input("Recommendations for Sanction: ")  
support_person = input(  "Was the student advised they may bring a support person? (Yes/No): " )  
written_statement = input(  "Was the student advised they may submit a written statement? (Yes/No): ")  
faculty_signature = input("Faculty Member's Typed Signature: ")  
faculty_signature_name = input("Faculty Member's Name: ")  
faculty_signature_date = input("Faculty Signature Date: ")  

try:  
    date_object = datetime.strptime(faculty_signature_date, "%Y/%m/%d").date() 
except ValueError: 
     print("Error: Please use the exact format yyyy-mm-dd") 

# Student information  

student_acknowledgement = input("Enter Student Name for Step Two: ")  
reviewed = input("Have you reviewed the form and evidence? (Yes/No): ")  
mytru_email = input("MyTRU Email: ") 

while "@mytru.ca" not in mytru_email: 

    mytru_email = input("Enter a valid TRU email: ") 
student_signature = input("Signature of Student: ")  

 

student_date = input("Date: ")  

try:  

    date_object = datetime.strptime(student_date, "%Y/%m/%d").date() 

except ValueError: 

    print("Error: Please use the exact format yyyy-mm-dd") 


# Faculty Member confirmation  
faculty_step3_signature = input("Signature of faculty member: ")  
faculty_step3_name = input("Name of Faculty Member: ")  
faculty_step3_date = input("Date (yyyy-mm-dd): ")  

try:  

    date_object = datetime.strptime(faculty_step3_date, "%Y/%m/%d").date() 

except ValueError: 

    print("Error: Please use the exact format yyyy-mm-dd") 
# Department Chair information  
chair_agreement = input("Chair agrees with the particulars? (Yes/No): ")  
chair_explanation = input("Chair explanation if no: ")  
chair_comments = input("Chair's Comments: ")  
chair_signature = input("Signature of Department Chair: ")  
chair_name = input("Name of Department Chair: ")  
chair_date = input("Date (yyyy-mm-dd): ")  

try:  

     date_object = datetime.strptime(chair_date, "%Y/%m/%d").date() 

except ValueError: 

     print("Error: Please use the exact format yyyy-mm-dd") 

#dean information
dean_agreement = input("Dean agrees with the particulars? (Yes/No): ")  
dean_explanation = input("Dean explanation if no: ")  
dean_comments = input("Dean's Comments: ")  
dean_signature = input("Signature of Dean: ")  
dean_name = input("Name of Dean: ")  
dean_date = input("Date (yyyy-mm-dd): ")  

try:  

    date_object = datetime.strptime(dean_date, "%Y/%m/%d").date() 

except ValueError: 

    print("Error: Please use the exact format yyyy-mm-dd") 
# Additional comments  
faculty_comments = input("Faculty Member Comments: ")  
student_comments = input("Student Comments: ")  
# Get the next record ID  


record_id = 1  

mydb = mysql.connector.connect(host="localhost", user="temi", passwd="NewPassword123!", database="campus report form")
print(mydb)


# mycursor = mydb.cursor()
# mycursor.execute("INSERT INTO `campus report form` VALUES (%s)", (record_id,))
# allrecords = mycursor.fetchall()
# for i in allrecords:
#     print(i)

 
# Store all values in one list  
record = [  
    str(record_id),  
    student_name,  
    student_number,  
    student_email,  
    faculty_name,  
    faculty_date,  
    course,  
    assignment,  
    department,  
    term,  
    violation,  
    sanction,  
    support_person,  
    written_statement,  
    faculty_signature,  
    faculty_signature_name,  
    faculty_signature_date,  
    student_acknowledgement,  
    reviewed,  
    mytru_email,  
    student_signature,  
    student_date,  
    faculty_step3_signature,  
    faculty_step3_name,  
    faculty_step3_date,  
    chair_agreement,  
    chair_explanation,  
    chair_comments,  
    chair_signature,  
    chair_name,  
    chair_date,  
    dean_agreement,  
    dean_explanation,  
    dean_comments,  
    dean_signature,  
    dean_name,  
    dean_date,  
    faculty_comments,  
    student_comments  
]  

# Clean values so each record stays on one line  
record = [  
    value.replace("\n", " ").replace("\r", " ").replace("|", "/")  
    for value in record  
]  
# Save one complete record as one line  
with open("case_reports.txt", "a", encoding="utf-8") as file:  
    file.write(" | ".join(record) + "\n")  
print("Case report saved successfully!")  
print("Record ID:", record_id)  
# Search for records  

search_value = input("\nEnter Record ID, Student Name, Student Number, or Faculty Name: ").strip().lower()  
found = False  

with open("case_reports.txt", "r", encoding="utf-8") as file:  
    for line in file:  
        saved_record = line.rstrip("\n").split(" | ")  
        if len(saved_record) == 39:  
            if (  
                search_value == saved_record[0].lower()  
                or search_value in saved_record[1].lower()  
                or search_value in saved_record[2].lower()  
                or search_value in saved_record[4].lower()  
         ):  
                print("\nCase Report Found")  
                print("-" * 40)  
                print("Record ID:", saved_record[0])  
                print("Student Name:", saved_record[1])  
                print("Student Number:", saved_record[2])  
                print("Student Email:", saved_record[3])  
                print("Faculty Name:", saved_record[4])  
                print("Faculty Date:", saved_record[5])  
                print("Course:", saved_record[6])  
                print("Assignment:", saved_record[7])  
                print("Department:", saved_record[8])  
                print("Term:", saved_record[9])  
                print("Violation:", saved_record[10])  
                print("Sanction:", saved_record[11])  
                print("Support Person Advised:", saved_record[12])  
                print("Written Statement Advised:", saved_record[13])  
                print("Faculty Signature:", saved_record[14])  
                print("Faculty Signature Name:", saved_record[15])  
                print("Faculty Signature Date:", saved_record[16])  
                print("Student Acknowledgement:", saved_record[17])  
                print("Evidence Reviewed:", saved_record[18])  
                print("MyTRU Email:", saved_record[19])  
                print("Student Signature:", saved_record[20])  
                print("Student Date:", saved_record[21])  
                print("Faculty Step 3 Signature:", saved_record[22])  
                print("Faculty Step 3 Name:", saved_record[23])  
                print("Faculty Step 3 Date:", saved_record[24])  
                print("Chair Agreement:", saved_record[25])  
                print("Chair Explanation:", saved_record[26])  
                print("Chair Comments:", saved_record[27])  
                print("Chair Signature:", saved_record[28])  
                print("Chair Name:", saved_record[29])  
                print("Chair Date:", saved_record[30])  
                print("Dean Agreement:", saved_record[31])  
                print("Dean Explanation:", saved_record[32])  
                print("Dean Comments:", saved_record[33])  
                print("Dean Signature:", saved_record[34])  
                print("Dean Name:", saved_record[35])  
                print("Dean Date:", saved_record[36])  
                print("Faculty Comments:", saved_record[37])  
                print("Student Comments:", saved_record[38])  
                print("-" * 40)  
                found = True  
if not found:  
    print("No matching records found.")  
# Modify or delete records  

FIELDS = [  
    "Record ID", "Student Name", "Student Number", "Student Email",  
    "Faculty Name", "Faculty Date", "Course", "Assignment", "Department",  
    "Term", "Violation", "Sanction", "Support Person Advised",  
    "Written Statement Advised", "Faculty Signature",  
    "Faculty Signature Name", "Faculty Signature Date",  
    "Student Acknowledgement", "Evidence Reviewed", "MyTRU Email",  
    "Student Signature", "Student Date", "Faculty Step 3 Signature",  
    "Faculty Step 3 Name", "Faculty Step 3 Date", "Chair Agreement",  
    "Chair Explanation", "Chair Comments", "Chair Signature", "Chair Name",  
    "Chair Date", "Dean Agreement", "Dean Explanation", "Dean Comments",  
    "Dean Signature", "Dean Name", "Dean Date", "Faculty Comments",  
    "Student Comments"  
]  

def load_records():  
    records = []  
    try:  
        with open("case_reports.txt", "r", encoding="utf-8") as file:  
            for line in file:  
                saved_record = line.rstrip("\n").split(" | ")  
                if len(saved_record) == len(FIELDS):  
                    records.append(saved_record)  
    except FileNotFoundError:  
        pass  
    return records  

def save_records(records):  
    with open("case_reports.txt", "w", encoding="utf-8") as file:  
        for saved_record in records:  
            file.write(" | ".join(saved_record) + "\n")  

def display_record(saved_record):  
    for field, value in zip(FIELDS, saved_record):  
        print(f"{field}: {value}")  

def modify_record():  
    records = load_records()  
    selected_id = input("\nEnter the Record ID to modify: ").strip()  
    for saved_record in records:  
        if saved_record[0] == selected_id:  
            print("\nCurrent record:")  
            display_record(saved_record)  
            print("\nPress Enter to keep the current value.")  
# Keep the record ID unchanged.  

            for index in range(1, len(FIELDS)):  
                new_value = input(f"{FIELDS[index]} [{saved_record[index]}]: ").strip()  
                if new_value:  
                    saved_record[index] = (new_value.replace("\n", " ").replace("\r", " ").replace("|", "/"))  

            save_records(records)  
            print("Record updated successfully.")  
            return  

    print("Record ID not found.")  

def delete_record():  
    records = load_records()  
    selected_id = input("\nEnter the Record ID to delete: ").strip()  
    for index, saved_record in enumerate(records):  
        if saved_record[0] == selected_id:   
            print("\nRecord to delete:")  
            display_record(saved_record)  
            confirm = input("Are you sure you want to delete it? (Yes/No): ").strip().lower()  
            if confirm == "yes":  
                records.pop(index)  
                save_records(records)  
                print("Record deleted successfully.")  
            else:  
                print("Deletion cancelled.")  
            return  

    print("Record ID not found.")  

# Ask which action to perform  

while True:  
    print("\nRecord Management")  
    print("1. Modify a record")  
    print("2. Delete a record")  
    print("3. Exit")  
    choice = input("Choose an option: ").strip()  
    if choice == "1":  
        modify_record()  
    elif choice == "2":  
        delete_record() 
    elif choice == "3":  
        print("Finished.")  
        break  
    else:  
        print("Invalid choice. Please enter 1, 2, or 3.")  

 