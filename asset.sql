-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Nov 09, 2024 at 10:35 AM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `asset`
--

-- --------------------------------------------------------

--
-- Table structure for table `assetanalytics`
--

CREATE TABLE `assetanalytics` (
  `AnalyticsID` int(11) NOT NULL,
  `AssetID` int(11) DEFAULT NULL,
  `UtilizationRate` decimal(5,2) DEFAULT NULL,
  `LifetimeCost` decimal(10,2) DEFAULT NULL,
  `DowntimeHours` int(11) DEFAULT NULL,
  `ReportDate` date DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `assetanalytics`
--

INSERT INTO `assetanalytics` (`AnalyticsID`, `AssetID`, `UtilizationRate`, `LifetimeCost`, `DowntimeHours`, `ReportDate`) VALUES
(1, 1, 85.50, 1500.00, 12, '2023-08-01'),
(2, 2, 70.30, 2000.00, 10, '2023-08-01');

-- --------------------------------------------------------

--
-- Table structure for table `assets`
--

CREATE TABLE `assets` (
  `AssetID` int(11) NOT NULL,
  `AssetName` varchar(100) DEFAULT NULL,
  `AssetType` varchar(50) DEFAULT NULL,
  `SerialNumber` varchar(50) DEFAULT NULL,
  `PurchaseDate` date DEFAULT NULL,
  `DeploymentDate` date DEFAULT NULL,
  `MaintenanceDate` date DEFAULT NULL,
  `UpgradeDate` date DEFAULT NULL,
  `DisposalDate` date DEFAULT NULL,
  `Status` enum('Active','In Maintenance','Upgraded','Disposed') DEFAULT NULL,
  `DepreciationRate` float DEFAULT NULL,
  `WarrantyExpiry` date DEFAULT NULL,
  `SupportContractExpiry` date DEFAULT NULL,
  `AssignedTo` varchar(100) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `assets`
--

INSERT INTO `assets` (`AssetID`, `AssetName`, `AssetType`, `SerialNumber`, `PurchaseDate`, `DeploymentDate`, `MaintenanceDate`, `UpgradeDate`, `DisposalDate`, `Status`, `DepreciationRate`, `WarrantyExpiry`, `SupportContractExpiry`, `AssignedTo`) VALUES
(1, 'Dell Desktop', 'Desktop', 'SN789012', '2022-08-20', '2022-08-25', '2023-02-15', '2024-01-05', NULL, 'Active', 10.5, '2025-08-20', '2024-08-20', 'Alice Johnson'),
(2, 'HP Printer', 'Printer', 'SN345678', '2021-05-10', '2021-05-12', NULL, NULL, '2025-05-10', 'Disposed', 12, '2023-05-10', '2023-05-10', 'Facilities'),
(4, 'Dell Latitude 5400', 'Laptop', 'SN12345', '2022-01-15', '2022-02-01', '2023-01-15', '2023-12-01', NULL, 'Active', 10, '2024-01-15', '2024-12-31', 'John Doe'),
(5, 'HP ProLiant DL380', 'Server', 'SN67890', '2021-05-22', '2021-06-01', '2023-05-22', '2023-10-10', '2024-11-09', 'In Maintenance', 8, '2023-05-22', '2023-12-31', '');

-- --------------------------------------------------------

--
-- Table structure for table `cloudservices`
--

CREATE TABLE `cloudservices` (
  `ServiceID` int(11) NOT NULL,
  `ServiceName` varchar(100) DEFAULT NULL,
  `Provider` varchar(50) DEFAULT NULL,
  `SubscriptionDate` date DEFAULT NULL,
  `ExpiryDate` date DEFAULT NULL,
  `AssignedUsers` text DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `cloudservices`
--

INSERT INTO `cloudservices` (`ServiceID`, `ServiceName`, `Provider`, `SubscriptionDate`, `ExpiryDate`, `AssignedUsers`) VALUES
(1, 'AWS Cloud', 'A', '2023-01-01', '2024-01-01', 'Alice, Bob, Charlie'),
(2, 'Azure DevOps', 'Azure', '2023-05-10', '2024-05-10', 'Development Team');

-- --------------------------------------------------------

--
-- Table structure for table `compliancerecords`
--

CREATE TABLE `compliancerecords` (
  `ComplianceID` int(11) NOT NULL,
  `ComplianceType` varchar(100) DEFAULT NULL,
  `Description` text DEFAULT NULL,
  `ComplianceDate` date DEFAULT NULL,
  `Status` enum('Pending','Compliant','Non-Compliant') DEFAULT NULL,
  `AssignedTo` varchar(100) DEFAULT NULL,
  `LastUpdated` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `compliancerecords`
--

INSERT INTO `compliancerecords` (`ComplianceID`, `ComplianceType`, `Description`, `ComplianceDate`, `Status`, `AssignedTo`, `LastUpdated`) VALUES
(1, 'Software License', 'Ensure compliance with Microsoft Office license', '2023-10-01', 'Pending', 'Compliance Officer', '2024-11-09 03:31:28'),
(2, 'Data Protection', 'GDPR compliance for personal data', '2023-09-01', 'Compliant', 'Data Privacy Team', '2024-11-09 03:31:28');

-- --------------------------------------------------------

--
-- Table structure for table `hardwareassets`
--

CREATE TABLE `hardwareassets` (
  `AssetID` int(11) NOT NULL,
  `AssetName` varchar(100) DEFAULT NULL,
  `AssetType` varchar(50) DEFAULT NULL,
  `SerialNumber` varchar(50) DEFAULT NULL,
  `PurchaseDate` date DEFAULT NULL,
  `Status` varchar(50) DEFAULT NULL,
  `AssignedTo` varchar(100) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `hardwareassets`
--

INSERT INTO `hardwareassets` (`AssetID`, `AssetName`, `AssetType`, `SerialNumber`, `PurchaseDate`, `Status`, `AssignedTo`) VALUES
(1, 'Dell Laptop', 'Laptop', 'SN123456', '2023-03-15', 'Active', 'John Doe'),
(2, 'HP Server', 'Server', 'SN654321', '2022-07-10', 'Active', 'IT Department'),
(3, 'Cisco Router ms', 'Routers', 'SN111222', '2021-12-05', 'Inactive', 'Networking Team');

-- --------------------------------------------------------

--
-- Table structure for table `maintenancesupportrecords`
--

CREATE TABLE `maintenancesupportrecords` (
  `RecordID` int(11) NOT NULL,
  `AssetID` int(11) NOT NULL,
  `MaintenanceDate` date NOT NULL,
  `MaintenanceType` varchar(50) NOT NULL,
  `Description` text DEFAULT NULL,
  `Status` varchar(20) NOT NULL,
  `ReportedBy` varchar(100) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `maintenancesupportrecords`
--

INSERT INTO `maintenancesupportrecords` (`RecordID`, `AssetID`, `MaintenanceDate`, `MaintenanceType`, `Description`, `Status`, `ReportedBy`) VALUES
(1, 1, '2023-04-10', 'Scheduled Maintenance', 'Quarterly system checkup', 'Completed', 'John Doe'),
(4, 1, '2023-01-15', 'Scheduled Maintenance', 'Routine hardware check and cleaning', 'Completed', 'John Doe'),
(5, 2, '2023-03-20', 'Ad-Hoc Repair', 'Replaced faulty RAM module', 'Completed', 'IT Support');

-- --------------------------------------------------------

--
-- Table structure for table `softwareassets`
--

CREATE TABLE `softwareassets` (
  `SoftwareID` int(11) NOT NULL,
  `SoftwareName` varchar(100) DEFAULT NULL,
  `LicenseKey` varchar(50) DEFAULT NULL,
  `MaxUsers` int(11) DEFAULT NULL,
  `AssignedTo` varchar(100) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `softwareassets`
--

INSERT INTO `softwareassets` (`SoftwareID`, `SoftwareName`, `LicenseKey`, `MaxUsers`, `AssignedTo`) VALUES
(1, 'Microsoft Office', 'ABCDEF-12345-GHIJK-67890', 50, 'Admin Team'),
(2, 'Adobe Photoshop', 'ZYXWV-54321-UTSRQ-09876', 20, 'Design Team'),
(3, 'Guna.UI2.WinForms.Internal.PlaceholderTextBox, Text: Adobe Photoshop', 'Guna.UI2.WinForms.Internal.PlaceholderTextBox, Tex', 0, 'Guna.UI2.WinForms.Internal.PlaceholderTextBox, Text: Design Team');

-- --------------------------------------------------------

--
-- Table structure for table `userassignments`
--

CREATE TABLE `userassignments` (
  `UserID` int(11) NOT NULL,
  `UserName` varchar(50) DEFAULT NULL,
  `Password` varchar(50) DEFAULT NULL,
  `Role` varchar(50) DEFAULT NULL,
  `Department` varchar(50) DEFAULT NULL,
  `AssetAssigned` varchar(100) DEFAULT NULL,
  `AccessLevel` enum('Admin','Technician','User') DEFAULT NULL,
  `AssignedBy` varchar(50) DEFAULT NULL,
  `DateAssigned` date DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `userassignments`
--

INSERT INTO `userassignments` (`UserID`, `UserName`, `Password`, `Role`, `Department`, `AssetAssigned`, `AccessLevel`, `AssignedBy`, `DateAssigned`) VALUES
(1, 'admin', 'admin', 'Admin', 'IT', 'None', 'Admin', 'System', '2024-11-08'),
(2, 'jsmith', 'password123', 'Technician', 'IT', 'Dell Laptop', 'Technician', 'Admin', '2023-09-01'),
(3, 'abrown', 'securepass', 'User', 'HR', 'HP Server', 'User', 'Admin', '2023-08-20');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `assetanalytics`
--
ALTER TABLE `assetanalytics`
  ADD PRIMARY KEY (`AnalyticsID`),
  ADD KEY `AssetID` (`AssetID`);

--
-- Indexes for table `assets`
--
ALTER TABLE `assets`
  ADD PRIMARY KEY (`AssetID`);

--
-- Indexes for table `cloudservices`
--
ALTER TABLE `cloudservices`
  ADD PRIMARY KEY (`ServiceID`);

--
-- Indexes for table `compliancerecords`
--
ALTER TABLE `compliancerecords`
  ADD PRIMARY KEY (`ComplianceID`);

--
-- Indexes for table `hardwareassets`
--
ALTER TABLE `hardwareassets`
  ADD PRIMARY KEY (`AssetID`);

--
-- Indexes for table `maintenancesupportrecords`
--
ALTER TABLE `maintenancesupportrecords`
  ADD PRIMARY KEY (`RecordID`),
  ADD KEY `AssetID` (`AssetID`);

--
-- Indexes for table `softwareassets`
--
ALTER TABLE `softwareassets`
  ADD PRIMARY KEY (`SoftwareID`);

--
-- Indexes for table `userassignments`
--
ALTER TABLE `userassignments`
  ADD PRIMARY KEY (`UserID`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `assetanalytics`
--
ALTER TABLE `assetanalytics`
  MODIFY `AnalyticsID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `assets`
--
ALTER TABLE `assets`
  MODIFY `AssetID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `cloudservices`
--
ALTER TABLE `cloudservices`
  MODIFY `ServiceID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `compliancerecords`
--
ALTER TABLE `compliancerecords`
  MODIFY `ComplianceID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `hardwareassets`
--
ALTER TABLE `hardwareassets`
  MODIFY `AssetID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT for table `maintenancesupportrecords`
--
ALTER TABLE `maintenancesupportrecords`
  MODIFY `RecordID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `softwareassets`
--
ALTER TABLE `softwareassets`
  MODIFY `SoftwareID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `userassignments`
--
ALTER TABLE `userassignments`
  MODIFY `UserID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `assetanalytics`
--
ALTER TABLE `assetanalytics`
  ADD CONSTRAINT `assetanalytics_ibfk_1` FOREIGN KEY (`AssetID`) REFERENCES `hardwareassets` (`AssetID`);

--
-- Constraints for table `maintenancesupportrecords`
--
ALTER TABLE `maintenancesupportrecords`
  ADD CONSTRAINT `maintenancesupportrecords_ibfk_1` FOREIGN KEY (`AssetID`) REFERENCES `hardwareassets` (`AssetID`) ON DELETE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
