using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SharpQuestData.Migrations
{
    /// <inheritdoc />
    public partial class DataSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "EmpId", "Address", "City", "DOB", "ExitDate", "JoinDate", "Name", "Phone", "SSN", "State", "Zip" },
                values: new object[,]
                {
                    { 1, "Jasmine Residency", "Rajkot", new DateTime(1987, 3, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2018, 8, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Alpana Patel", "+91 9876543101", "100001", "Gujarat", "390483" },
                    { 2, "Cedar Apartments", "Vadodara", new DateTime(1994, 2, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2019, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Harish Mehta", "+91 9876543102", "100002", "Gujarat", "391404" },
                    { 3, "Cedar Lane", "Vadodara", new DateTime(1975, 10, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2016, 10, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sanjay Singh", "+91 9876543103", "100003", "Gujarat", "384268" },
                    { 4, "Lakeview Apartments", "Chennai", new DateTime(1975, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2012, 2, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Neha Patel", "+91 9876543104", "100004", "Tamil Nadu", "387352" },
                    { 5, "Golden Gate", "Kochi", new DateTime(1983, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2014, 5, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sneha Patel", "+91 9876543105", "100005", "Kerala", "380165" },
                    { 6, "Cedar Apartments", "Surat", new DateTime(1974, 8, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2012, 10, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Priya Patel", "+91 9876543106", "100006", "Gujarat", "380398" },
                    { 7, "Lotus Residency", "Rajkot", new DateTime(1973, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2021, 11, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2019, 6, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rita Patel", "+91 9876543107", "100007", "Gujarat", "383133" },
                    { 8, "Green Meadows", "Vadodara", new DateTime(1982, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2020, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Akash Nair", "+91 9876543108", "100008", "Gujarat", "385740" },
                    { 9, "Cypress Residency", "Kochi", new DateTime(1999, 10, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2018, 4, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2014, 10, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jayesh Rao", "+91 9876543109", "100009", "Kerala", "382494" },
                    { 10, "Rose Gardens", "Chennai", new DateTime(1995, 11, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2012, 5, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rupal Kulkarni", "+91 9876543110", "100010", "Tamil Nadu", "381623" },
                    { 11, "Brooklyn Apartments", "Hyderabad", new DateTime(1970, 10, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2016, 4, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Harish Chaudhary", "+91 9876543111", "100011", "Telangana", "399078" },
                    { 12, "Lakeview Apartments", "Pune", new DateTime(1972, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2022, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2015, 5, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Anita Trivedi", "+91 9876543112", "100012", "Maharashtra", "382013" },
                    { 13, "Silver Oak", "Vadodara", new DateTime(1961, 5, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2019, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Richa Iyer", "+91 9876543113", "100013", "Gujarat", "394465" },
                    { 14, "Sunset Villas", "Surat", new DateTime(2002, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2022, 10, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rupal Trivedi", "+91 9876543114", "100014", "Gujarat", "390558" },
                    { 15, "Maple Residency", "Hyderabad", new DateTime(2000, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2017, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rahul Jain", "+91 9876543115", "100015", "Telangana", "389821" },
                    { 16, "Orchid Residency", "Delhi", new DateTime(1986, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2023, 8, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Alpana Kumar", "+91 9876543116", "100016", "Delhi", "390537" },
                    { 17, "Sunrise Apartments", "Surat", new DateTime(2000, 6, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2013, 10, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Suresh Mehta", "+91 9876543117", "100017", "Gujarat", "389547" },
                    { 18, "Oak Park", "Rajkot", new DateTime(2000, 2, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2020, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rita Mehta", "+91 9876543118", "100018", "Gujarat", "397398" },
                    { 19, "Blue Horizon", "Vadodara", new DateTime(1976, 2, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2020, 1, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Harish Singh", "+91 9876543119", "100019", "Gujarat", "391819" },
                    { 20, "Rose Gardens", "Rajkot", new DateTime(1970, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2021, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kunal Shah", "+91 9876543120", "100020", "Gujarat", "396983" },
                    { 21, "Sunrise Apartments", "Vadodara", new DateTime(1960, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2021, 4, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nisha Joshi", "+91 9876543121", "100021", "Gujarat", "390558" },
                    { 22, "Palm Grove", "Mumbai", new DateTime(1975, 4, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2014, 5, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rahul Patel", "+91 9876543122", "100022", "Maharashtra", "382967" },
                    { 23, "Oakwood Homes", "Nagpur", new DateTime(1989, 10, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2016, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pooja Jain", "+91 9876543123", "100023", "Maharashtra", "399107" },
                    { 24, "Maple Residency", "Vadodara", new DateTime(1990, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2020, 4, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2011, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mira Reddy", "+91 9876543124", "100024", "Gujarat", "384034" },
                    { 25, "Green Meadows", "Delhi", new DateTime(1987, 7, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2019, 5, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sanjay Nair", "+91 9876543125", "100025", "Delhi", "398663" },
                    { 26, "Blue Horizon", "Ahmedabad", new DateTime(1985, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2015, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Naina Chaudhary", "+91 9876543126", "100026", "Gujarat", "385135" },
                    { 27, "Sunset Boulevard", "Ahmedabad", new DateTime(1991, 3, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2014, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Harish Gupta", "+91 9876543127", "100027", "Gujarat", "381419" },
                    { 28, "Lakeview Apartments", "Vadodara", new DateTime(1971, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2018, 7, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Karan Kapoor", "+91 9876543128", "100028", "Gujarat", "382505" },
                    { 29, "Oak Park", "Bengaluru", new DateTime(1994, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2020, 6, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2016, 6, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Akash Patel", "+91 9876543129", "100029", "Karnataka", "381917" },
                    { 30, "Tulip Heights", "Kochi", new DateTime(1965, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2015, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Richa Trivedi", "+91 9876543130", "100030", "Kerala", "381894" },
                    { 31, "Sunrise Apartments", "Rajkot", new DateTime(1977, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2019, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2010, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kunal Shah", "+91 9876543131", "100031", "Gujarat", "387884" },
                    { 32, "Cypress Residency", "Ahmedabad", new DateTime(1998, 3, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2014, 11, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sanjay Chaudhary", "+91 9876543132", "100032", "Gujarat", "381546" },
                    { 33, "Green Avenue", "Kochi", new DateTime(1967, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2017, 6, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rina Sharma", "+91 9876543133", "100033", "Kerala", "390449" },
                    { 34, "Rosewood Park", "Ahmedabad", new DateTime(1980, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2023, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Naina Iyer", "+91 9876543134", "100034", "Gujarat", "393504" },
                    { 35, "Oak Park", "Bengaluru", new DateTime(1970, 12, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2019, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rahul Shah", "+91 9876543135", "100035", "Karnataka", "380388" },
                    { 36, "Green Avenue", "Rajkot", new DateTime(1996, 11, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2012, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vishal Kulkarni", "+91 9876543136", "100036", "Gujarat", "385448" },
                    { 37, "Orchid Residency", "Surat", new DateTime(1972, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2019, 8, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2013, 10, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Meera Jain", "+91 9876543137", "100037", "Gujarat", "395788" },
                    { 38, "Hillview Apartments", "Rajkot", new DateTime(1985, 10, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2022, 5, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vikram Mehta", "+91 9876543138", "100038", "Gujarat", "398809" },
                    { 39, "Rajpath club", "Ahmedabad", new DateTime(1963, 7, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2013, 9, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kavita Verma", "+91 9876543139", "100039", "Gujarat", "381899" },
                    { 40, "Golden Gate", "Hyderabad", new DateTime(1992, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2019, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vikram Joshi", "+91 9876543140", "100040", "Telangana", "389513" },
                    { 41, "Lakeview Apartments", "Hyderabad", new DateTime(1997, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2021, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rita Desai", "+91 9876543141", "100041", "Telangana", "389145" },
                    { 42, "Golden Gate", "Rajkot", new DateTime(1970, 4, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2023, 4, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Alpana Joshi", "+91 9876543142", "100042", "Gujarat", "384480" },
                    { 43, "Brooklyn Apartments", "Ahmedabad", new DateTime(1983, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2023, 2, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Akash Nair", "+91 9876543143", "100043", "Gujarat", "398179" },
                    { 44, "Palm Grove", "Vadodara", new DateTime(1994, 5, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2024, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jayesh Trivedi", "+91 9876543144", "100044", "Gujarat", "390332" },
                    { 45, "Maple Residency", "Surat", new DateTime(1998, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2011, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Meera Jain", "+91 9876543145", "100045", "Gujarat", "393173" },
                    { 46, "Emerald Residency", "Vadodara", new DateTime(1981, 2, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2018, 10, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rahul Kumar", "+91 9876543146", "100046", "Gujarat", "393437" },
                    { 47, "Brooklyn Apartments", "Ahmedabad", new DateTime(1964, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2013, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Meera Shah", "+91 9876543147", "100047", "Gujarat", "390252" },
                    { 48, "Jasmine Residency", "Vadodara", new DateTime(2002, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2016, 3, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Devang Kapoor", "+91 9876543148", "100048", "Gujarat", "380773" },
                    { 49, "Crystal Towers", "Bengaluru", new DateTime(1966, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2022, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2016, 2, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ankit Desai", "+91 9876543149", "100049", "Karnataka", "380588" },
                    { 50, "Magnolia Villa", "Vadodara", new DateTime(1977, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2019, 7, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rita Nair", "+91 9876543150", "100050", "Gujarat", "399653" },
                    { 51, "Oakwood Homes", "Surat", new DateTime(1975, 9, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2015, 6, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Anita Kumar", "+91 9876543151", "100051", "Gujarat", "392219" },
                    { 52, "Cedar Lane", "Surat", new DateTime(1969, 7, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2012, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sneha Kapoor", "+91 9876543152", "100052", "Gujarat", "395424" },
                    { 53, "Sunrise Apartments", "Hyderabad", new DateTime(1977, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2021, 2, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rupal Kapoor", "+91 9876543153", "100053", "Telangana", "387841" },
                    { 54, "Palm Grove", "Surat", new DateTime(1996, 5, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2014, 7, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rina Rao", "+91 9876543154", "100054", "Gujarat", "383667" },
                    { 55, "Tulip Heights", "Kochi", new DateTime(1982, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2021, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2015, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Alpana Joshi", "+91 9876543155", "100055", "Kerala", "380526" },
                    { 56, "Emerald Residency", "Hyderabad", new DateTime(1988, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2017, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Richa Iyer", "+91 9876543156", "100056", "Telangana", "399807" },
                    { 57, "Green Avenue", "Surat", new DateTime(1999, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2014, 7, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Karan Joshi", "+91 9876543157", "100057", "Gujarat", "383741" },
                    { 58, "Rajpath club", "Surat", new DateTime(1981, 9, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2024, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hitesh Gupta", "+91 9876543158", "100058", "Gujarat", "398552" },
                    { 59, "Jasmine Residency", "Bengaluru", new DateTime(1988, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2013, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Alka Singh", "+91 9876543159", "100059", "Karnataka", "390725" },
                    { 60, "Rosewood Park", "Vadodara", new DateTime(1967, 8, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 8, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2016, 2, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Anita Joshi", "+91 9876543160", "100060", "Gujarat", "385653" },
                    { 61, "Lily Park", "Rajkot", new DateTime(1996, 8, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2019, 6, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sneha Joshi", "+91 9876543161", "100061", "Gujarat", "389824" },
                    { 62, "Maple Residency", "Vadodara", new DateTime(1981, 2, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2022, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2019, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Karan Jain", "+91 9876543162", "100062", "Gujarat", "399830" },
                    { 63, "Jasmine Residency", "Surat", new DateTime(1985, 2, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2012, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Karan Joshi", "+91 9876543163", "100063", "Gujarat", "387295" },
                    { 64, "Cypress Residency", "Rajkot", new DateTime(1965, 8, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2013, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Neha Reddy", "+91 9876543164", "100064", "Gujarat", "384301" },
                    { 65, "Magnolia Villa", "Kochi", new DateTime(1994, 5, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2022, 7, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Karan Shah", "+91 9876543165", "100065", "Kerala", "393531" },
                    { 66, "Rajpath club", "Delhi", new DateTime(1978, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2024, 2, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pooja Gupta", "+91 9876543166", "100066", "Delhi", "394239" },
                    { 67, "Crystal Towers", "Surat", new DateTime(1991, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2018, 10, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2017, 7, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jayesh Kulkarni", "+91 9876543167", "100067", "Gujarat", "394258" },
                    { 68, "Silver Oak", "Ahmedabad", new DateTime(1998, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2018, 11, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2016, 10, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Meera Jain", "+91 9876543168", "100068", "Gujarat", "382989" },
                    { 69, "Sunset Boulevard", "Rajkot", new DateTime(1991, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2010, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sneha Shah", "+91 9876543169", "100069", "Gujarat", "392867" },
                    { 70, "Sunrise Apartments", "Vadodara", new DateTime(1967, 10, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2012, 10, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vikram Kulkarni", "+91 9876543170", "100070", "Gujarat", "397155" },
                    { 71, "Magnolia Villa", "Rajkot", new DateTime(1995, 4, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2019, 2, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Devang Patel", "+91 9876543171", "100071", "Gujarat", "392932" },
                    { 72, "Sunset Villas", "Mumbai", new DateTime(1964, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2016, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Meera Kapoor", "+91 9876543172", "100072", "Maharashtra", "381878" },
                    { 73, "Brooklyn Apartments", "Kochi", new DateTime(2001, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2015, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rohit Patel", "+91 9876543173", "100073", "Kerala", "389031" },
                    { 74, "Jasmine Residency", "Delhi", new DateTime(1990, 7, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2017, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tarun Rao", "+91 9876543174", "100074", "Delhi", "386508" },
                    { 75, "Brooklyn Apartments", "Rajkot", new DateTime(1975, 4, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2015, 7, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Priya Kapoor", "+91 9876543175", "100075", "Gujarat", "396330" },
                    { 76, "Lotus Residency", "Rajkot", new DateTime(1995, 5, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2016, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rohit Chaudhary", "+91 9876543176", "100076", "Gujarat", "399784" },
                    { 77, "Cedar Lane", "Bengaluru", new DateTime(1968, 4, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2023, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sneha Trivedi", "+91 9876543177", "100077", "Karnataka", "397109" },
                    { 78, "Sunset Boulevard", "Delhi", new DateTime(1983, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2024, 2, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kiran Kumar", "+91 9876543178", "100078", "Delhi", "380112" },
                    { 79, "Oak Park", "Surat", new DateTime(1963, 4, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2018, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2017, 10, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rina Shah", "+91 9876543179", "100079", "Gujarat", "385247" },
                    { 80, "Rosewood Park", "Rajkot", new DateTime(1997, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2019, 4, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kavita Verma", "+91 9876543180", "100080", "Gujarat", "395955" },
                    { 81, "Green Meadows", "Surat", new DateTime(2003, 3, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2021, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Suresh Kumar", "+91 9876543181", "100081", "Gujarat", "385138" },
                    { 82, "Crystal Towers", "Surat", new DateTime(1963, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2011, 11, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vishal Chaudhary", "+91 9876543182", "100082", "Gujarat", "394816" },
                    { 83, "Cedar Apartments", "Surat", new DateTime(1974, 2, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2022, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2012, 8, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Neha Verma", "+91 9876543183", "100083", "Gujarat", "395517" },
                    { 84, "Lotus Residency", "Delhi", new DateTime(1981, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2014, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mira Iyer", "+91 9876543184", "100084", "Delhi", "396113" },
                    { 85, "Crystal Towers", "Rajkot", new DateTime(1977, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2023, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rahul Sharma", "+91 9876543185", "100085", "Gujarat", "391030" },
                    { 86, "Crystal Towers", "Surat", new DateTime(1972, 4, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2011, 10, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Naina Singh", "+91 9876543186", "100086", "Gujarat", "384638" },
                    { 87, "Lotus Residency", "Rajkot", new DateTime(1989, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2023, 3, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Alka Mehta", "+91 9876543187", "100087", "Gujarat", "396808" },
                    { 88, "Orchid Residency", "Rajkot", new DateTime(1995, 5, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2021, 10, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2018, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Akash Joshi", "+91 9876543188", "100088", "Gujarat", "394825" },
                    { 89, "Sunset Boulevard", "Surat", new DateTime(1984, 7, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2017, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vikram Chaudhary", "+91 9876543189", "100089", "Gujarat", "391907" },
                    { 90, "Cedar Apartments", "Ahmedabad", new DateTime(1965, 8, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2010, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Priya Reddy", "+91 9876543190", "100090", "Gujarat", "396093" },
                    { 91, "Golden Gate", "Chennai", new DateTime(1995, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2018, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Anita Shah", "+91 9876543191", "100091", "Tamil Nadu", "398140" },
                    { 92, "Orchid Residency", "Ahmedabad", new DateTime(1973, 10, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2022, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2020, 2, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kavita Rao", "+91 9876543192", "100092", "Gujarat", "392841" },
                    { 93, "Sunset Boulevard", "Rajkot", new DateTime(1965, 9, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2016, 2, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rita Joshi", "+91 9876543193", "100093", "Gujarat", "383588" },
                    { 94, "Rajpath club", "Vadodara", new DateTime(1967, 4, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2024, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rahul Kulkarni", "+91 9876543194", "100094", "Gujarat", "389432" },
                    { 95, "Green Meadows", "Rajkot", new DateTime(1977, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2010, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sneha Kulkarni", "+91 9876543195", "100095", "Gujarat", "385505" },
                    { 96, "Jasmine Residency", "Vadodara", new DateTime(1994, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2023, 7, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Manish Mehta", "+91 9876543196", "100096", "Gujarat", "392156" },
                    { 97, "Cypress Residency", "Vadodara", new DateTime(1995, 3, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2020, 6, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Priya Desai", "+91 9876543197", "100097", "Gujarat", "391369" },
                    { 98, "Lakeview Apartments", "Mumbai", new DateTime(1990, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2017, 6, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hitesh Sharma", "+91 9876543198", "100098", "Maharashtra", "384556" },
                    { 99, "Maple Residency", "Rajkot", new DateTime(1999, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2013, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2011, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Suresh Shah", "+91 9876543199", "100099", "Gujarat", "387242" },
                    { 100, "Brooklyn Apartments", "Vadodara", new DateTime(1992, 5, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2023, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nisha Kulkarni", "+91 9876543200", "100100", "Gujarat", "395943" },
                    { 101, "Green Avenue", "Nagpur", new DateTime(1981, 6, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2017, 3, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Neha Singh", "+91 9876543201", "100101", "Maharashtra", "384166" },
                    { 102, "Lily Park", "Delhi", new DateTime(1969, 10, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2018, 5, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vikram Desai", "+91 9876543202", "100102", "Delhi", "384034" },
                    { 103, "Blue Horizon", "Mumbai", new DateTime(1988, 10, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2019, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Naina Joshi", "+91 9876543203", "100103", "Maharashtra", "391206" },
                    { 104, "Cedar Lane", "Rajkot", new DateTime(1977, 11, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2022, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Akash Sharma", "+91 9876543204", "100104", "Gujarat", "385377" },
                    { 105, "Sunset Boulevard", "Rajkot", new DateTime(1968, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2023, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Manish Singh", "+91 9876543205", "100105", "Gujarat", "382170" },
                    { 106, "Oak Park", "Chennai", new DateTime(1986, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2018, 10, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sneha Trivedi", "+91 9876543206", "100106", "Tamil Nadu", "387574" },
                    { 107, "Oakwood Homes", "Ahmedabad", new DateTime(1999, 6, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2022, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sneha Mehta", "+91 9876543207", "100107", "Gujarat", "393375" },
                    { 108, "Lily Park", "Ahmedabad", new DateTime(1997, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2022, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mira Patel", "+91 9876543208", "100108", "Gujarat", "393769" },
                    { 109, "Pine Crest", "Ahmedabad", new DateTime(1994, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2021, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Alka Patel", "+91 9876543209", "100109", "Gujarat", "386686" },
                    { 110, "Magnolia Villa", "Kochi", new DateTime(1983, 4, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2020, 8, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nisha Patel", "+91 9876543210", "100110", "Kerala", "380757" },
                    { 111, "Rose Gardens", "Ahmedabad", new DateTime(1975, 9, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2022, 8, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Suresh Nair", "+91 9876543211", "100111", "Gujarat", "396453" },
                    { 112, "Magnolia Villa", "Surat", new DateTime(2002, 4, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2022, 5, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2019, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pooja Chaudhary", "+91 9876543212", "100112", "Gujarat", "389860" },
                    { 113, "Orchid Residency", "Chennai", new DateTime(1991, 3, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2021, 9, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Deepa Mehta", "+91 9876543213", "100113", "Tamil Nadu", "390007" },
                    { 114, "Crystal Towers", "Rajkot", new DateTime(1996, 10, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2023, 4, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rahul Desai", "+91 9876543214", "100114", "Gujarat", "397329" },
                    { 115, "Sunrise Apartments", "Rajkot", new DateTime(1962, 11, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2022, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sneha Kumar", "+91 9876543215", "100115", "Gujarat", "397771" },
                    { 116, "Oakwood Homes", "Rajkot", new DateTime(1991, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2012, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pooja Sharma", "+91 9876543216", "100116", "Gujarat", "381697" },
                    { 117, "Green Meadows", "Ahmedabad", new DateTime(1964, 6, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2014, 4, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vikram Joshi", "+91 9876543217", "100117", "Gujarat", "391155" },
                    { 118, "Golden Gate", "Vadodara", new DateTime(1971, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2020, 10, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hitesh Joshi", "+91 9876543218", "100118", "Gujarat", "396082" },
                    { 119, "Sunset Villas", "Rajkot", new DateTime(1982, 10, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2022, 10, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rohit Reddy", "+91 9876543219", "100119", "Gujarat", "389940" },
                    { 120, "Lily Park", "Ahmedabad", new DateTime(1986, 6, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2017, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vikram Patel", "+91 9876543220", "100120", "Gujarat", "384774" },
                    { 121, "Magnolia Villa", "Rajkot", new DateTime(1981, 6, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2016, 6, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Anita Desai", "+91 9876543221", "100121", "Gujarat", "390430" },
                    { 122, "Cypress Residency", "Rajkot", new DateTime(1993, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2015, 4, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ankit Jain", "+91 9876543222", "100122", "Gujarat", "392783" },
                    { 123, "Blue Horizon", "Ahmedabad", new DateTime(1998, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2022, 2, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rohit Patel", "+91 9876543223", "100123", "Gujarat", "397513" },
                    { 124, "Oak Park", "Chennai", new DateTime(1970, 9, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2021, 6, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Devang Reddy", "+91 9876543224", "100124", "Tamil Nadu", "386018" },
                    { 125, "Oakwood Homes", "Delhi", new DateTime(1963, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Karan Iyer", "+91 9876543225", "100125", "Delhi", "394396" },
                    { 126, "Cedar Lane", "Nagpur", new DateTime(2001, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2016, 1, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kavita Kulkarni", "+91 9876543226", "100126", "Maharashtra", "394163" }
                });

            migrationBuilder.InsertData(
                table: "EmployeeSalary",
                columns: new[] { "Id", "EmpId", "FromDate", "Salary", "Title", "ToDate" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2017, 10, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 1126450.23m, "Team Lead", null },
                    { 2, 2, new DateTime(2023, 3, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 418338.78m, "HR Executive", null },
                    { 3, 3, new DateTime(2020, 4, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 769852.94m, "Data Analyst", null },
                    { 4, 4, new DateTime(2020, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 441929.34m, "Business Analyst", new DateTime(2021, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, 5, new DateTime(2023, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1905966.93m, "Data Analyst", null },
                    { 6, 6, new DateTime(2018, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 400985.01m, "DevOps Engineer", null },
                    { 7, 7, new DateTime(2022, 10, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 908710.69m, "Business Analyst", null },
                    { 8, 8, new DateTime(2019, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 753885.09m, "Senior Developer", null },
                    { 9, 9, new DateTime(2021, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 428120.42m, "Team Lead", null },
                    { 10, 10, new DateTime(2024, 6, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1989925.4m, "Business Analyst", null },
                    { 11, 11, new DateTime(2019, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1308604.01m, "Software Engineer", null },
                    { 12, 12, new DateTime(2021, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1490687.56m, "QA Analyst", null },
                    { 13, 13, new DateTime(2018, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1756989.62m, "Project Manager", new DateTime(2021, 4, 24, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 14, 14, new DateTime(2020, 6, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 1248469.79m, "HR Executive", new DateTime(2023, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 15, 15, new DateTime(2020, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 1901191.05m, "Project Manager", new DateTime(2022, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 16, 16, new DateTime(2024, 4, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 1204078.23m, "QA Analyst", null },
                    { 17, 17, new DateTime(2019, 10, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 672814.45m, "Senior Developer", null },
                    { 18, 18, new DateTime(2020, 5, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 879440.51m, "Business Analyst", null },
                    { 19, 19, new DateTime(2022, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 654249.92m, "Software Engineer", null },
                    { 20, 20, new DateTime(2018, 6, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 1285952.78m, "UI/UX Designer", null },
                    { 21, 21, new DateTime(2018, 5, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 1445378.86m, "HR Executive", null },
                    { 22, 22, new DateTime(2022, 8, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 737031.57m, "Business Analyst", null },
                    { 23, 23, new DateTime(2020, 7, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 1276314.94m, "HR Executive", new DateTime(2021, 7, 12, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 24, 24, new DateTime(2023, 2, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 1718210.64m, "Data Analyst", null },
                    { 25, 25, new DateTime(2024, 3, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 1234120.51m, "Software Engineer", null },
                    { 26, 26, new DateTime(2020, 11, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 494047.48m, "DevOps Engineer", null },
                    { 27, 27, new DateTime(2024, 1, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 1143792.88m, "QA Analyst", null },
                    { 28, 28, new DateTime(2018, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1228239.92m, "Project Manager", null },
                    { 29, 29, new DateTime(2023, 10, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 1595205.48m, "Data Analyst", null },
                    { 30, 30, new DateTime(2018, 3, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 1872757.61m, "Project Manager", new DateTime(2021, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 31, 31, new DateTime(2021, 3, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 400704.65m, "HR Executive", new DateTime(2024, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 32, 32, new DateTime(2019, 9, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 1880903.39m, "Software Engineer", null },
                    { 33, 33, new DateTime(2021, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 1922290.4m, "Senior Developer", null },
                    { 34, 34, new DateTime(2019, 4, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 760365.15m, "Team Lead", null },
                    { 35, 35, new DateTime(2021, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 880139.88m, "Team Lead", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 36, 36, new DateTime(2024, 5, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 1088752.09m, "Team Lead", null },
                    { 37, 37, new DateTime(2019, 7, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 1374003.81m, "Data Analyst", null },
                    { 38, 38, new DateTime(2017, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 628312.96m, "Senior Developer", null },
                    { 39, 39, new DateTime(2022, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 1631542.68m, "Project Manager", new DateTime(2024, 10, 26, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 40, 40, new DateTime(2023, 7, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 1028547.09m, "Data Analyst", null },
                    { 41, 41, new DateTime(2019, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 1997366.03m, "UI/UX Designer", null },
                    { 42, 42, new DateTime(2022, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 648743.92m, "Business Analyst", null },
                    { 43, 43, new DateTime(2022, 5, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1199410.69m, "Software Engineer", null },
                    { 44, 44, new DateTime(2024, 2, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 1319017.75m, "Senior Developer", null },
                    { 45, 45, new DateTime(2021, 7, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 1677573.74m, "Business Analyst", new DateTime(2024, 7, 9, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 46, 46, new DateTime(2020, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1576451.93m, "Project Manager", null },
                    { 47, 47, new DateTime(2019, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 1917535.53m, "QA Analyst", new DateTime(2023, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 48, 48, new DateTime(2022, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 594481.56m, "QA Analyst", null },
                    { 49, 49, new DateTime(2020, 7, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 1160250.42m, "UI/UX Designer", null },
                    { 50, 50, new DateTime(2023, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 716984.01m, "Team Lead", null },
                    { 51, 51, new DateTime(2023, 5, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 903631.89m, "DevOps Engineer", null },
                    { 52, 52, new DateTime(2018, 2, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 745549.99m, "Project Manager", new DateTime(2021, 2, 12, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 53, 53, new DateTime(2019, 6, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 626998.45m, "HR Executive", null },
                    { 54, 54, new DateTime(2022, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1579194.88m, "DevOps Engineer", null },
                    { 55, 55, new DateTime(2018, 7, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 1515249.03m, "UI/UX Designer", new DateTime(2019, 5, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 56, 56, new DateTime(2024, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 786547.69m, "Software Engineer", null },
                    { 57, 57, new DateTime(2018, 3, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 1401028.9m, "QA Analyst", null },
                    { 58, 58, new DateTime(2020, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 673972.14m, "Senior Developer", null },
                    { 59, 59, new DateTime(2019, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 1730914.0m, "Team Lead", null },
                    { 60, 60, new DateTime(2021, 6, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 1145757.84m, "Team Lead", null },
                    { 61, 61, new DateTime(2020, 10, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 1671256.51m, "DevOps Engineer", null },
                    { 62, 62, new DateTime(2021, 10, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 1592717.72m, "Software Engineer", null },
                    { 63, 63, new DateTime(2023, 5, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 1353949.73m, "Team Lead", new DateTime(2025, 4, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 64, 64, new DateTime(2018, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 502344.61m, "QA Analyst", null },
                    { 65, 65, new DateTime(2017, 6, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1237554.87m, "Senior Developer", null },
                    { 66, 66, new DateTime(2017, 10, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 1711624.56m, "DevOps Engineer", null },
                    { 67, 67, new DateTime(2023, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1557506.89m, "Project Manager", null },
                    { 68, 68, new DateTime(2020, 7, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 875198.79m, "QA Analyst", null },
                    { 69, 69, new DateTime(2017, 5, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 1345960.96m, "DevOps Engineer", null },
                    { 70, 70, new DateTime(2018, 11, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 1926849.13m, "Senior Developer", new DateTime(2019, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 71, 71, new DateTime(2018, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 1822716.67m, "Senior Developer", new DateTime(2022, 10, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 72, 72, new DateTime(2021, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 1556578.4m, "Software Engineer", null },
                    { 73, 73, new DateTime(2022, 7, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 749781.64m, "Project Manager", null },
                    { 74, 74, new DateTime(2017, 8, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 1938267.76m, "Senior Developer", null },
                    { 75, 75, new DateTime(2022, 7, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 1202573.55m, "Data Analyst", null },
                    { 76, 76, new DateTime(2023, 10, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1429551.15m, "Data Analyst", null },
                    { 77, 77, new DateTime(2024, 3, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 1569861.82m, "Senior Developer", null },
                    { 78, 78, new DateTime(2017, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 1001251.97m, "Software Engineer", null },
                    { 79, 79, new DateTime(2023, 3, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 1911140.96m, "Team Lead", null },
                    { 80, 80, new DateTime(2024, 2, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 914455.67m, "Project Manager", null },
                    { 81, 81, new DateTime(2021, 2, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 1940434.42m, "DevOps Engineer", null },
                    { 82, 82, new DateTime(2019, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 1412560.51m, "Software Engineer", new DateTime(2022, 5, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 83, 83, new DateTime(2023, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1339208.69m, "HR Executive", null },
                    { 84, 84, new DateTime(2020, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 1625321.92m, "Project Manager", null },
                    { 85, 85, new DateTime(2022, 6, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 900396.76m, "DevOps Engineer", new DateTime(2023, 6, 26, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 86, 86, new DateTime(2023, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 613014.01m, "Project Manager", null },
                    { 87, 87, new DateTime(2019, 10, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 808429.12m, "Team Lead", null },
                    { 88, 88, new DateTime(2019, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1385106.79m, "UI/UX Designer", null },
                    { 89, 89, new DateTime(2019, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 1090330.87m, "Project Manager", null },
                    { 90, 90, new DateTime(2017, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1787218.44m, "Senior Developer", null },
                    { 91, 91, new DateTime(2020, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 678308.07m, "Software Engineer", null },
                    { 92, 92, new DateTime(2020, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 1788484.09m, "QA Analyst", null },
                    { 93, 93, new DateTime(2020, 6, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 1113687.96m, "Project Manager", new DateTime(2022, 3, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 94, 94, new DateTime(2019, 7, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 1550647.84m, "DevOps Engineer", null },
                    { 95, 95, new DateTime(2024, 6, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 1025857.48m, "DevOps Engineer", null },
                    { 96, 96, new DateTime(2022, 7, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 1658868.24m, "UI/UX Designer", new DateTime(2025, 7, 2, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 97, 97, new DateTime(2021, 9, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 1938767.53m, "Team Lead", null },
                    { 98, 98, new DateTime(2021, 4, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 1545510.8m, "DevOps Engineer", new DateTime(2023, 7, 24, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 99, 99, new DateTime(2023, 4, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 688057.23m, "Project Manager", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 100, 100, new DateTime(2018, 4, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 1945489.59m, "Senior Developer", new DateTime(2020, 2, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 101, 101, new DateTime(2023, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 819436.06m, "Data Analyst", null },
                    { 102, 102, new DateTime(2023, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 530752.51m, "HR Executive", null },
                    { 103, 103, new DateTime(2021, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 900215.13m, "Project Manager", new DateTime(2023, 7, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 104, 104, new DateTime(2019, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 425084.45m, "DevOps Engineer", new DateTime(2020, 10, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 105, 105, new DateTime(2022, 10, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 1962216.84m, "QA Analyst", null },
                    { 106, 106, new DateTime(2021, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 1097535.4m, "HR Executive", new DateTime(2024, 7, 16, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 107, 107, new DateTime(2020, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1102818.25m, "Project Manager", null },
                    { 108, 108, new DateTime(2024, 7, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 440780.41m, "Data Analyst", null },
                    { 109, 109, new DateTime(2020, 8, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 1640509.4m, "Team Lead", new DateTime(2021, 11, 16, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 110, 110, new DateTime(2020, 9, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 429405.73m, "Software Engineer", null },
                    { 111, 111, new DateTime(2018, 2, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 1698472.74m, "Project Manager", null },
                    { 112, 112, new DateTime(2023, 6, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 1445942.44m, "HR Executive", null },
                    { 113, 113, new DateTime(2018, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 1216660.69m, "QA Analyst", new DateTime(2019, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 114, 114, new DateTime(2024, 7, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 782588.28m, "QA Analyst", null },
                    { 115, 115, new DateTime(2020, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 433378.97m, "HR Executive", null },
                    { 116, 116, new DateTime(2018, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1902266.14m, "Project Manager", null },
                    { 117, 117, new DateTime(2024, 5, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 1962876.8m, "DevOps Engineer", null },
                    { 118, 118, new DateTime(2023, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 1124215.84m, "QA Analyst", null },
                    { 119, 119, new DateTime(2023, 3, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 1095841.31m, "Business Analyst", null },
                    { 120, 120, new DateTime(2018, 5, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 1948349.87m, "Data Analyst", null },
                    { 121, 121, new DateTime(2024, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 1013065.17m, "Data Analyst", null },
                    { 122, 122, new DateTime(2019, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 1984797.59m, "Business Analyst", null },
                    { 123, 123, new DateTime(2023, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 770602.48m, "Business Analyst", null },
                    { 124, 124, new DateTime(2018, 6, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 866213.51m, "Data Analyst", new DateTime(2021, 5, 4, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 125, 125, new DateTime(2019, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1208641.15m, "Business Analyst", null },
                    { 126, 126, new DateTime(2018, 10, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 1079811.48m, "Data Analyst", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "EmployeeSalary",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmpId",
                keyValue: 126);
        }
    }
}
