-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: May 05, 2026 at 08:38 AM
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
-- Database: `system`
--

-- --------------------------------------------------------

--
-- Table structure for table `inventory`
--

CREATE TABLE `inventory` (
  `id` int(255) NOT NULL,
  `user_id` int(255) NOT NULL,
  `prodname` varchar(255) NOT NULL,
  `stocks` int(255) NOT NULL,
  `cost` int(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `inventory`
--

INSERT INTO `inventory` (`id`, `user_id`, `prodname`, `stocks`, `cost`) VALUES
(1, 2, 'Airforce one', 765, 3000),
(2, 2, 'Air Jordan One', 878, 5500),
(3, 2, 'Alpha Fly Three', 884, 2500),
(4, 2, 'Airmax Dn', 916, 8500),
(5, 2, 'Dunk Low', 911, 6100),
(6, 3, 'Panda pen', 1000, 11),
(7, 2, 'Samba Og', 845, 6800),
(8, 3, 'Sign Pen', 1000, 20),
(9, 3, 'Pilot G2', 1000, 80),
(10, 3, 'Dong-A', 1000, 28),
(13, 3, 'Uni Pin', 1000, 139);

-- --------------------------------------------------------

--
-- Table structure for table `sales`
--

CREATE TABLE `sales` (
  `id` int(255) NOT NULL,
  `user_id` int(255) NOT NULL,
  `datetime` datetime NOT NULL,
  `prodname` varchar(255) NOT NULL,
  `quantity` int(255) NOT NULL,
  `totalcost` int(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `sales`
--

INSERT INTO `sales` (`id`, `user_id`, `datetime`, `prodname`, `quantity`, `totalcost`) VALUES
(1, 2, '2026-05-03 10:26:52', 'Airforce One', 2, 6000),
(2, 2, '2026-05-03 17:28:26', 'Samba Og', 5, 34000),
(3, 2, '2026-05-03 17:29:44', 'Alpha Fly Three', 10, 25000),
(4, 2, '2026-05-03 17:29:49', 'Air Jordan One', 1, 5500),
(5, 2, '2026-05-03 17:29:57', 'Dunk Low', 20, 122000),
(6, 2, '2026-05-03 17:30:05', 'Airforce One', 10, 30000),
(7, 2, '2026-05-03 17:30:26', 'Airmax Dn', 5, 42500),
(8, 2, '2026-05-03 17:31:08', 'Samba Og', 10, 68000),
(9, 2, '2026-05-03 17:32:40', 'Air Jordan One', 14, 77000),
(10, 2, '2026-05-03 17:32:48', 'Alpha Fly Three', 20, 50000),
(11, 2, '2026-05-03 17:32:54', 'Airmax Dn', 15, 127500),
(12, 2, '2026-05-03 17:33:03', 'Dunk Low', 40, 244000),
(13, 2, '2026-05-03 17:33:13', 'Samba Og', 50, 340000),
(14, 2, '2026-05-03 17:35:50', 'Samba Og', 50, 340000),
(15, 2, '2026-05-03 17:36:05', 'Dunk Low', 25, 152500),
(16, 2, '2026-05-03 17:36:29', 'Airmax Dn', 50, 425000),
(17, 2, '2026-05-03 17:36:37', 'Airmax Dn', 1, 8500),
(18, 2, '2026-05-03 17:36:41', 'Airforce One', 3, 9000),
(19, 2, '2026-05-03 17:36:46', 'Airmax Dn', 4, 34000),
(20, 2, '2026-05-03 17:36:52', 'Dunk Low', 1, 6100),
(21, 2, '2026-05-03 17:36:59', 'Samba Og', 2, 13600),
(22, 2, '2026-05-03 17:37:04', 'Air Jordan One', 1, 5500),
(23, 2, '2026-05-03 17:37:10', 'Samba Og', 4, 27200),
(24, 2, '2026-05-03 17:37:15', 'Airforce One', 2, 6000),
(25, 2, '2026-05-03 17:37:25', 'Airforce One', 2, 6000),
(26, 2, '2026-05-03 17:37:32', 'Airmax Dn', 2, 17000),
(27, 2, '2026-05-03 17:43:30', 'Alpha Fly Three', 2, 5000),
(28, 2, '2026-05-03 17:43:36', 'Alpha Fly Three', 1, 2500),
(29, 2, '2026-05-03 17:43:40', 'Samba Og', 1, 6800),
(30, 2, '2026-05-03 17:43:44', 'Airmax Dn', 1, 8500),
(31, 2, '2026-05-03 17:43:48', 'Airforce One', 1, 3000),
(32, 2, '2026-05-03 17:43:51', 'Samba Og', 1, 6800),
(33, 2, '2026-05-03 17:44:14', 'Dunk Low', 3, 18300),
(34, 2, '2026-05-03 17:44:24', 'Air Jordan One', 100, 550000),
(35, 2, '2026-05-03 17:44:29', 'Airmax Dn', 1, 8500),
(36, 2, '2026-05-03 17:44:34', 'Samba Og', 5, 34000),
(37, 2, '2026-05-03 17:44:40', 'Airmax Dn', 5, 42500),
(38, 2, '2026-05-03 17:44:53', 'Alpha Fly Three', 50, 125000),
(39, 2, '2026-05-03 17:47:25', 'Samba Og', 2, 13600),
(40, 2, '2026-05-03 17:47:33', 'Airforce One', 1, 3000),
(41, 2, '2026-05-03 17:47:44', 'Alpha Fly Three', 3, 7500),
(42, 2, '2026-05-03 17:47:55', 'Alpha Fly Three', 30, 75000),
(43, 2, '2026-05-03 17:48:01', 'Samba Og', 25, 170000),
(44, 2, '2026-05-03 17:48:08', 'Airforce One', 10, 30000),
(45, 2, '2026-05-03 18:57:42', 'Airforce One', 200, 600000),
(46, 2, '2026-05-03 18:59:06', 'Air Jordan One', 1, 5500),
(47, 2, '2026-05-03 19:05:48', 'Airforce One', 1, 3000),
(48, 2, '2026-05-05 10:26:03', 'Air Jordan One', 5, 27500),
(49, 2, '2026-05-05 14:28:28', 'Airforce One', 5, 15000);

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `user_id` int(255) NOT NULL,
  `username` varchar(99) NOT NULL,
  `password` varchar(99) NOT NULL,
  `status` varchar(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `users`
--

INSERT INTO `users` (`user_id`, `username`, `password`, `status`) VALUES
(1, 'Admin', '123', 'enabled'),
(2, 'User1', '123', 'enabled'),
(3, 'User2', '123', 'enabled');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `inventory`
--
ALTER TABLE `inventory`
  ADD PRIMARY KEY (`id`),
  ADD KEY `er` (`user_id`);

--
-- Indexes for table `sales`
--
ALTER TABLE `sales`
  ADD PRIMARY KEY (`id`),
  ADD KEY `err` (`user_id`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`user_id`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `inventory`
--
ALTER TABLE `inventory`
  MODIFY `id` int(255) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=21;

--
-- AUTO_INCREMENT for table `sales`
--
ALTER TABLE `sales`
  MODIFY `id` int(255) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=50;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `user_id` int(255) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `inventory`
--
ALTER TABLE `inventory`
  ADD CONSTRAINT `er` FOREIGN KEY (`user_id`) REFERENCES `users` (`user_id`);

--
-- Constraints for table `sales`
--
ALTER TABLE `sales`
  ADD CONSTRAINT `err` FOREIGN KEY (`user_id`) REFERENCES `users` (`user_id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
