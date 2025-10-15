==========================================================================================================================
Scaffolding Database Tables
==========================================================================================================================

Step 1: 
	Open Package Manager Console and select "Infrastructure/Legal4Creatives.Data" as the Default Project.

Step 2: 
	Run the below command in the Package Manager Console:

	Scaffold-DbContext "server=52.149.142.221;user=dotnet_l4cdev;password=nwQqugLN;database=dotnet_l4cdev;" MySql.Data.EntityFrameworkCore -OutputDir Entity -Context "LCContext" -f

Step 3: 
	After successful execution of the above command, open LCContext class. In this class, remove the OnConfiguring method.

==========================================================================================================================
Database Details Development Server
==========================================================================================================================
Database: dotnet_l4cdev
Username: dotnet_l4cdev
Host: 52.149.142.221
Password: nwQqugLN


PHP MyAdmin Login for DB: 
URL : https://52.149.142.221:2031/pma/
Username: dotnet_l4cdev
Password: nwQqugLN


==========================================================================================================================
Database Details Staging/QA/Testing Server
==========================================================================================================================
Database: dotnet_l4cQA
Username: dotnet_l4cQA
Host: 52.149.142.221
Password: dc26wVSj


PHP MyAdmin Login for DB: 
URL : https://52.149.142.221:2031/pma/
Username: dotnet_l4cQA
Password: dc26wVSj

Host Details
Site URL :- legal4creatives.evdpl.com
Host: 52.191.208.162
User: legal4creatives
Pass:P66rtW$vH



