# EquipmentLeaseManager

INSTRUKCJA URUCHOMIENIA:

Program powinien się uruchomić automatycznie wraz z "Program.cs".
Przy pierwszym uruchomieniu program wyświetli informację, że uruchomienie polecenia "help" wyświetli poniższą listę poleceń:

Available commands:
help - displays this message
add <user/equipment> <parameters> - adds a user or equipment to the system.
USER parameters:
        login password user_type(Student/Employee) name surname
EQUIPMENT parameters:
        equipment_type properties
        Each property has its own set of parameters.
        Type 'help equipment' for more details.
select <user/equipment/clear> <user_login/equipment_id> - selects a user, equipment or clears selection.
forceq <avail/unavail> - changes the availability status of the selected equipment.
displayselect - displays the currently selected user or equipment.
display <lease/ulease/eq/user> <params> - displays equipment depending on lease status.
LEASE params:
        noret - displays active leases
        ontime - displays leases returned on time
        overdue - displays leases returned past the return date.
Ulease narrows the results to the currently selected user.
EQ params:
        [avail/unavail] - displays all equipment of the selected availability.
USER and ULEASE params:
        None. USER displays all users, ULEASE displays all leases of the selected user.
lease lease_length [lease_date] - takes the selected user and eqipment and leases it.
return - takes the selected user and eqipment and returns the item.
report - display a quick report.
exit - exits the program.

--------------------------------------------------------------------------------------

Mój program składa się z 3 części:
- klas podstawowych - zawartych w folderze "Classes" - na nich operuje cały program
- klas zarządzających - zawartych w folderze "Managers" - odpowaiadają za logikę biznesową oraz zarządzają klasami podstawowymi. Każdy menedżer zarządza jedną klasą podstawową.
- plik "Program.cs" - zawiera CLI.

Wybrałem ten podział plików ze względu na to, że każda klasa odpowiada za jedną rzecz, co ułatwia szukanie błędów bądź rozbudowę systemu. Można łatwo znaleźć wadliwy moduł, a podzielenie programu na kilka mniejszych plików sprawia, że znalezienie błędu/analiza kodu w takim pliku trwa krócej aniżeli jakby wszystko znajdowałoby się w, na przykład "Program.cs".