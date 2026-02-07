-- phpMyAdmin SQL Dump
-- Base de données : `suivi`
-- Compatible MySQL/MariaDB

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

-- --------------------------------------------------------
-- Structure de la table `role`
-- --------------------------------------------------------

CREATE TABLE IF NOT EXISTS `role` (
  `id_role` int(11) NOT NULL AUTO_INCREMENT,
  `nom_role` varchar(50) NOT NULL,
  `description` varchar(150) NOT NULL,
  `created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id_role`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------
-- Structure de la table `services`
-- --------------------------------------------------------

CREATE TABLE IF NOT EXISTS `services` (
  `id_service` int(11) NOT NULL AUTO_INCREMENT,
  `nom_service` varchar(100) NOT NULL,
  `description` varchar(200) NOT NULL,
  `Created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id_service`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------
-- Structure de la table `categorie`
-- --------------------------------------------------------

CREATE TABLE IF NOT EXISTS `categorie` (
  `id_categorie` int(11) NOT NULL AUTO_INCREMENT,
  `nom_categorie` varchar(100) NOT NULL,
  `description` varchar(200) NOT NULL,
  PRIMARY KEY (`id_categorie`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------
-- Structure de la table `utilisateur`
-- --------------------------------------------------------

CREATE TABLE IF NOT EXISTS `utilisateur` (
  `id_user` int(11) NOT NULL AUTO_INCREMENT,
  `matricule` varchar(50) NOT NULL,
  `nom` varchar(100) NOT NULL,
  `prenom` varchar(100) NOT NULL,
  `email` varchar(150) NOT NULL,
  `mdp` varchar(255) NOT NULL,
  `id_role` int(11) NOT NULL,
  `statut` enum('ACTIF','INACTIF') NOT NULL DEFAULT 'ACTIF',
  `created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id_user`),
  UNIQUE KEY `matricule` (`matricule`),
  KEY `id_role` (`id_role`),
  CONSTRAINT `utilisateur_ibfk_1` FOREIGN KEY (`id_role`) REFERENCES `role` (`id_role`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------
-- Structure de la table `budgets`
-- --------------------------------------------------------

CREATE TABLE IF NOT EXISTS `budgets` (
  `id_budget` int(11) NOT NULL AUTO_INCREMENT,
  `libelle` varchar(100) NOT NULL,
  `montant_total` decimal(12,2) NOT NULL,
  `montant_consomme` decimal(12,2) NOT NULL DEFAULT 0.00,
  `periode` enum('MENSUEL','ANNUEL') NOT NULL,
  `date_debut` date NOT NULL,
  `date_fin` date NOT NULL,
  `id_service` int(11) NOT NULL,
  `statut` enum('ACTIF','INACTIF','EN_ATTENTE','REFUSE') NOT NULL DEFAULT 'EN_ATTENTE',
  `created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id_budget`),
  KEY `id_service` (`id_service`),
  CONSTRAINT `budgets_ibfk_1` FOREIGN KEY (`id_service`) REFERENCES `services` (`id_service`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------
-- Structure de la table `depense`
-- --------------------------------------------------------

CREATE TABLE IF NOT EXISTS `depense` (
  `id_depense` int(11) NOT NULL AUTO_INCREMENT,
  `libelle` varchar(150) NOT NULL,
  `montant` decimal(12,2) NOT NULL,
  `date_depense` date NOT NULL,
  `description` text NOT NULL,
  `statut` enum('EN_ATTENTE','VALIDE','REFUSE') NOT NULL DEFAULT 'EN_ATTENTE',
  `id_user` int(11) NOT NULL,
  `id_budget` int(11) NOT NULL,
  `id_categorie` int(11) NOT NULL,
  `created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id_depense`),
  KEY `id_user` (`id_user`),
  KEY `id_categorie` (`id_categorie`),
  KEY `id_budget` (`id_budget`),
  CONSTRAINT `depense_ibfk_1` FOREIGN KEY (`id_user`) REFERENCES `utilisateur` (`id_user`),
  CONSTRAINT `depense_ibfk_2` FOREIGN KEY (`id_categorie`) REFERENCES `categorie` (`id_categorie`),
  CONSTRAINT `depense_ibfk_3` FOREIGN KEY (`id_budget`) REFERENCES `budgets` (`id_budget`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------
-- Structure de la table `historique`
-- --------------------------------------------------------

CREATE TABLE IF NOT EXISTS `historique` (
  `id_historique` int(11) NOT NULL AUTO_INCREMENT,
  `action` varchar(200) NOT NULL,
  `table_concernee` varchar(50) NOT NULL,
  `id_element` int(11) NOT NULL,
  `id_user` int(11) NOT NULL,
  `date_action` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id_historique`),
  KEY `id_user` (`id_user`),
  CONSTRAINT `historique_ibfk_1` FOREIGN KEY (`id_user`) REFERENCES `utilisateur` (`id_user`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------
-- Structure de la table `notification`
-- --------------------------------------------------------

CREATE TABLE IF NOT EXISTS `notification` (
  `id_notification` int(11) NOT NULL AUTO_INCREMENT,
  `message` varchar(255) NOT NULL,
  `type` enum('INFO','ALERTE','ERREUR') NOT NULL,
  `lu` tinyint(1) NOT NULL DEFAULT 0,
  `id_user` int(11) NOT NULL,
  `created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id_notification`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------
-- DONNÉES INITIALES
-- --------------------------------------------------------

-- Insérer des Rôles
INSERT INTO `role` (`nom_role`, `description`) VALUES 
('Admin', 'Accès total au système'),
('Utilisateur', 'Saisie dépenses uniquement'),
('Manager', 'Validation des dépenses');

-- Insérer des Services
INSERT INTO `services` (`nom_service`, `description`) VALUES 
('Direction Générale', 'Service de direction'),
('Informatique', 'Service IT'),
('Marketing', 'Service marketing et communication'),
('Ressources Humaines', 'Service RH');

-- Insérer des Catégories
INSERT INTO `categorie` (`nom_categorie`, `description`) VALUES 
('Transport', 'Frais de déplacement'),
('Restauration', 'Frais de repas'),
('Matériel de bureau', 'Fournitures et équipements'),
('Logiciels & Licences', 'Abonnements et licences informatiques');

-- Insérer un Utilisateur Test (Mot de passe: 1234)
INSERT INTO `utilisateur` (`matricule`, `nom`, `prenom`, `email`, `mdp`, `id_role`) VALUES 
('MAT001', 'Doe', 'John', 'john.doe@email.com', '1234', 1);

COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
