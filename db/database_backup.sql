-- MySQL dump 10.13  Distrib 8.0.43, for Win64 (x86_64)
--
-- Host: localhost    Database: modbusdb
-- ------------------------------------------------------
-- Server version	8.0.43

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `alarmlogs`
--

DROP TABLE IF EXISTS `alarmlogs`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `alarmlogs` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `AlarmRuleId` int NOT NULL,
  `Value` double NOT NULL,
  `Timestamp` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`Id`),
  KEY `AlarmRuleId` (`AlarmRuleId`),
  CONSTRAINT `alarmlogs_ibfk_1` FOREIGN KEY (`AlarmRuleId`) REFERENCES `alarmrules` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `alarmlogs`
--

LOCK TABLES `alarmlogs` WRITE;
/*!40000 ALTER TABLE `alarmlogs` DISABLE KEYS */;
/*!40000 ALTER TABLE `alarmlogs` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `alarmrules`
--

DROP TABLE IF EXISTS `alarmrules`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `alarmrules` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Name` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `TagId` int NOT NULL,
  `Operator` enum('>','<','=','>=','<=') COLLATE utf8mb4_unicode_ci NOT NULL,
  `ThresholdValue` double NOT NULL,
  `Level` enum('Low','Medium','High') COLLATE utf8mb4_unicode_ci DEFAULT 'Low',
  `IsActive` tinyint(1) DEFAULT '1',
  `CreatedAt` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`Id`),
  KEY `TagId` (`TagId`),
  CONSTRAINT `alarmrules_ibfk_1` FOREIGN KEY (`TagId`) REFERENCES `tags` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `alarmrules`
--

LOCK TABLES `alarmrules` WRITE;
/*!40000 ALTER TABLE `alarmrules` DISABLE KEYS */;
/*!40000 ALTER TABLE `alarmrules` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `dataloggers`
--

DROP TABLE IF EXISTS `dataloggers`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `dataloggers` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Name` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `TagId` int NOT NULL,
  `IntervalSeconds` int DEFAULT '60',
  `CreatedAt` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`Id`),
  KEY `TagId` (`TagId`),
  CONSTRAINT `dataloggers_ibfk_1` FOREIGN KEY (`TagId`) REFERENCES `tags` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `dataloggers`
--

LOCK TABLES `dataloggers` WRITE;
/*!40000 ALTER TABLE `dataloggers` DISABLE KEYS */;
/*!40000 ALTER TABLE `dataloggers` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `devices`
--

DROP TABLE IF EXISTS `devices`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `devices` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Name` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Protocol` enum('ModbusTCP','ModbusRTU') COLLATE utf8mb4_unicode_ci NOT NULL,
  `IpAddress` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Port` int DEFAULT NULL,
  `SerialPort` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `BaudRate` int DEFAULT NULL,
  `DataBits` tinyint DEFAULT NULL,
  `StopBits` tinyint DEFAULT NULL,
  `Parity` enum('None','Even','Odd') COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `SlaveId` tinyint NOT NULL,
  `Description` text COLLATE utf8mb4_unicode_ci,
  `CreatedAt` datetime DEFAULT CURRENT_TIMESTAMP,
  `UpdatedAt` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  `IsActive` tinyint(1) DEFAULT '1',
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `devices`
--

LOCK TABLES `devices` WRITE;
/*!40000 ALTER TABLE `devices` DISABLE KEYS */;
INSERT INTO `devices` VALUES (2,'DV1234','ModbusTCP','192.168.3.194',502,NULL,9600,8,1,NULL,1,'Hello','2025-08-10 16:27:07','2025-08-10 16:27:07',1),(3,'DV1234','ModbusRTU',NULL,502,'COM12',115200,8,1,'None',2,'RTU','2025-08-10 16:28:12','2025-08-10 16:28:12',1);
/*!40000 ALTER TABLE `devices` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `loggerentries`
--

DROP TABLE IF EXISTS `loggerentries`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `loggerentries` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `TagId` int NOT NULL,
  `Value` double NOT NULL,
  `Timestamp` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`Id`),
  KEY `TagId` (`TagId`,`Timestamp`),
  CONSTRAINT `loggerentries_ibfk_1` FOREIGN KEY (`TagId`) REFERENCES `tags` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=381 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `loggerentries`
--

LOCK TABLES `loggerentries` WRITE;
/*!40000 ALTER TABLE `loggerentries` DISABLE KEYS */;
/*!40000 ALTER TABLE `loggerentries` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `tags`
--

DROP TABLE IF EXISTS `tags`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `tags` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `DeviceId` int NOT NULL,
  `Name` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Address` smallint NOT NULL,
  `DataType` enum('UShort','Short','Float','Int','Bool') COLLATE utf8mb4_unicode_ci DEFAULT 'UShort',
  `Unit` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `CreatedAt` datetime DEFAULT CURRENT_TIMESTAMP,
  `UpdatedAt` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`Id`),
  KEY `DeviceId` (`DeviceId`)
) ENGINE=InnoDB AUTO_INCREMENT=13 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tags`
--

LOCK TABLES `tags` WRITE;
/*!40000 ALTER TABLE `tags` DISABLE KEYS */;
/*!40000 ALTER TABLE `tags` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `users` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Username` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `PasswordHash` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `FullName` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Role` enum('Admin','User') COLLATE utf8mb4_unicode_ci DEFAULT 'User',
  `CreatedAt` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `Username` (`Username`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `users`
--

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES (1,'admin','$2a$11$Qf8uX8MdhnLBDlJ6UsasbuJQpXsLDJYw52BvrFuAdX6d1w1P2mg7C','Administrator','Admin','2025-08-06 10:16:09'),(2,'user','$2a$11$GMN8Otvbpwnw.z7psl32ROxqo7F/M0OQWmCeLTSoPMuw07SzRgR.y',NULL,'User','2025-08-09 10:54:10');
/*!40000 ALTER TABLE `users` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2025-08-11  8:48:09
