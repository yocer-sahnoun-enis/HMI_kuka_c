CREATE TABLE Alertes (
    id_alerte INTEGER PRIMARY KEY AUTOINCREMENT,
    systeme_id INTEGER NOT NULL,
    code_defaut TEXT NOT NULL,
    description TEXT NOT NULL,
	Colonne INTEGER NOT NULL
);

-- Système 1: Défauts Disque
INSERT INTO Alertes (systeme_id, code_defaut, description,Colonne) VALUES
(1, 'A.1001', 'Défaut capteur avant vérin disque (I_CapAvVerindisque)', 1),
(1, 'A.1002', 'Défaut capteur arrière vérin disque (I_CapArVerindisque)', 2),
(1, 'A.1003', 'Défaut capteur avant blocage (I_CapAvBlocage)', 3),
(1, 'A.1004', 'Défaut capteur arrière blocage (I_CapArBlocage)', 4);

-- Système 2: Défauts Scie
INSERT INTO Alertes (systeme_id, code_defaut, description,Colonne) VALUES
(2, 'A.2001', 'Défaut capteur ruban scie (I_CptRubanScie)', 1),
(2, 'A.2002', 'Défaut système découpe scie additionnel (I_AddSysDecoupagescie)', 2);

-- Système 3: Défauts Émerisage
INSERT INTO Alertes (systeme_id, code_defaut, description,Colonne) VALUES
(3, 'A.3001', 'Défaut système d''émerisage additionnel (I_AddSysEmerisage)', 1),
(3, 'A.3002', 'Défaut capteur galet S1 (I_CptGaletS1)', 2),
(3, 'A.3003', 'Défaut capteur pince 1 avant (I_CptPince1AV)', 3),
(3, 'A.3004', 'Défaut capteur pince 2 avant (I_CptPince2AV)', 4),
(3, 'A.3005', 'Défaut capteur galet S2 (I_CptGaletS2)', 5);

-- Système 4: Défauts Convoyeur
INSERT INTO Alertes (systeme_id, code_defaut, description,Colonne) VALUES
(4, 'A.4001', 'Défaut capteur tendeur ruban (I_CptTendeurRuban)', 1),
(4, 'A.4002', 'Défaut système déchargement additionnel (I_AddSysDechargement)', 2);

-- Système 5: Défauts Robot
INSERT INTO Alertes (systeme_id, code_defaut, description,Colonne) VALUES
(5, 'A.5001', 'Défaut capteur avant plateau 1 (I_CptAvantPlateau1)', 1),
(5, 'A.5002', 'Défaut capteur arrière plateau 1 (I_CptArrierePlateau1)', 2),
(5, 'A.5003', 'Défaut capteur avant plateau 2 (I_CptAvantPlateau2)', 3),
(5, 'A.5004', 'Défaut capteur arrière plateau 2 (I_CptArrierePlateau2)', 4),
(5, 'A.5005', 'Défaut capteur avant plateau 3 (I_CptAvantPlateau3)', 5),
(5, 'A.5006', 'Défaut capteur arrière plateau 3 (I_CptArrierePlateau3)', 6),
(5, 'A.5007', 'Défaut capteur avant plateau 4 (I_CptAvantPlateau4)', 7),
(5, 'A.5008', 'Défaut capteur arrière plateau 4 (I_CptArrierePlateau4)', 8),
(5, 'A.5009', 'Défaut capteur avant séparateur (I_CptAvantSep)', 9),
(5, 'A.5010', 'Défaut capteur arrière séparateur (I_CptArrieresep)', 10),
(5, 'A.5011', 'Défaut bouton plateau 1 (I_BtnPlateau1)', 11),
(5, 'A.5012', 'Défaut bouton plateau 2 (I_BtnPlateau2)', 12),
(5, 'A.5013', 'Défaut bouton plateau 3 (I_BtnPlateau3)', 13),
(5, 'A.5014', 'Défaut bouton plateau 4 (I_BtnPlateau4)', 14);

-- Système 6: Défauts Sécurité
INSERT INTO Alertes (systeme_id, code_defaut, description,Colonne) VALUES
(6, 'A.6001', 'Défaut détecteur de cycle (I_DCY)', 1),
(6, 'A.6002', 'Défaut arrêt d''urgence (I_ARU)', 2),
(6, 'A.6003', 'Défaut pressostat (I_Pressostat)', 3),
(6, 'A.6004', 'Défaut sélecteur de mode (I_Selecteur)', 4),
(6, 'A.6005', 'Défaut capteur porte 1 (I_CptPorte1)', 5),
(6, 'A.6006', 'Défaut capteur porte 2 (I_CptPorte2)', 6),
(6, 'A.6007', 'Défaut capteur porte 3 (I_CptPorte3)', 7),
(6, 'A.6008', 'Défaut capteur porte chargement 1 (I_CptPortecharg1)', 8),
(6, 'A.6009', 'Défaut capteur porte chargement 2 (I_CptPortecharg2)', 9),
(6, 'A.6010', 'Température système élevée (SYS_TEMP)', 10),
(6, 'A.6011', 'Tension hors limites (SYS_VOLT)', 11),
(6, 'A.6012', 'Défaut communication (SYS_COMM)', 12),
(6, 'A.6013', 'Charge CPU excessive (SYS_CPU)', 13),
(6, 'A.6014', 'Mémoire insuffisante (SYS_MEM)', 14);