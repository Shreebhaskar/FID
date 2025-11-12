-- MySQL dump 10.13  Distrib 8.0.29, for Win64 (x86_64)
--
-- Host: 127.0.0.1    Database: paymentservice
-- ------------------------------------------------------
-- Server version	8.0.29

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
-- Table structure for table `itg_client_system_info`
--

DROP TABLE IF EXISTS `itg_client_system_info`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `itg_client_system_info` (
  `CLIENT_SYSTEM_INFO_ID` bigint NOT NULL,
  `CLIENT_NAME` varchar(500) COLLATE utf8mb4_unicode_ci NOT NULL,
  `CLIENT_CODE` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
  `CONNECTION_STRING` varchar(2000) COLLATE utf8mb4_unicode_ci NOT NULL,
  `EFFECTIVE_DATE` datetime NOT NULL,
  `STATUS_ID` int NOT NULL,
  `STATUS_VALUE` varchar(5) COLLATE utf8mb4_unicode_ci NOT NULL,
  `CREATED_BY` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `CREATED_DATE` datetime NOT NULL,
  `MODIFIED_BY` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `MODIFIED_DATE` datetime NOT NULL,
  `UPDATE_SEQ` bigint NOT NULL,
  `DELETED_FLAG` char(1) COLLATE utf8mb4_unicode_ci NOT NULL,
  `REFERENCE_ID` bigint NOT NULL,
  PRIMARY KEY (`CLIENT_SYSTEM_INFO_ID`),
  UNIQUE KEY `CLIENT_SYSTEM_INFO_ID` (`CLIENT_SYSTEM_INFO_ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `itg_client_system_info`
--

LOCK TABLES `itg_client_system_info` WRITE;
/*!40000 ALTER TABLE `itg_client_system_info` DISABLE KEYS */;
/*!40000 ALTER TABLE `itg_client_system_info` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2022-06-19 15:51:38
