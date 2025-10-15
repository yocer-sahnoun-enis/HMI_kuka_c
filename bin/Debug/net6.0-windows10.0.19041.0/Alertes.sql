-- Création de la table Alertes
CREATE TABLE Alertes (
    id_alerte INTEGER PRIMARY KEY AUTOINCREMENT,
    systeme_id INTEGER NOT NULL,
    code_defaut TEXT NOT NULL,
    description TEXT NOT NULL,
	Colonne INTEGER NOT NULL
);

-- Système 1: Défauts Disque
INSERT INTO Alertes (systeme_id, code_defaut, description,Colonne) VALUES
(1, 'A.1001', 'Défaut capteur avant vérin disque (I_CapAvVerindisque)',1),
(1, 'A.1002', 'Défaut capteur arrière vérin disque (I_CapArVerindisque)',2),
(1, 'A.1003', 'Défaut capteur avant blocage (I_CapAvBlocage)',3),
(1, 'A.1004', 'Défaut capteur arrière blocage (I_CapArBlocage)',4),
(1, 'A.1005', 'Défaut avance disque (O_V_Avancedisque)',5),
(1, 'A.1006', 'Défaut recule disque (O_V_Reculedisque)',6),
(1, 'A.1007', 'Défaut avance blocage disque (O_V_avanceblocagedisque)',7),
(1, 'A.1008', 'Défaut recule blocage disque (O_V_reculeblocagedisque)',8),
(1, 'A.1009', 'Défaut moteur disque (O_V_Moteurdisc)',9);

-- Système 2: Défauts Scie
INSERT INTO Alertes (systeme_id, code_defaut, description,Colonne) VALUES
(2, 'A.2001', 'Défaut moteur scie (O_V_MoteurScie)',1),
(2, 'A.2002', 'Défaut capteur ruban scie (I_CptRubanScie)',2),
(2, 'A.2003', 'Défaut système découpe scie additionnel (I_AddSysDecoupagescie)',3);

-- Système 3: Défauts Émerisage
INSERT INTO Alertes (systeme_id, code_defaut, description,Colonne) VALUES
(3, 'A.3001', 'Défaut sens rotation émerisage (O_V_sensrotationEmir)',1),
(3, 'A.3002', 'Défaut activation variateur émerisage (O_V_ActvVariateurEmir)',2),
(3, 'A.3003', 'Défaut système d''émerisage additionnel (I_AddSysEmerisage)',3),
(3, 'A.3004', 'Défaut capteur galet S1 (I_CptGaletS1)',4),
(3, 'A.3005', 'Défaut capteur pince 1 avant (I_CptPince1AV)',5),
(3, 'A.3006', 'Défaut capteur pince 2 avant (I_CptPince2AV)',6),
(3, 'A.3007', 'Défaut capteur galet S2 (I_CptGaletS2)',7);

-- Système 4: Défauts Convoyeur
INSERT INTO Alertes (systeme_id, code_defaut, description,Colonne) VALUES
(4, 'A.4001', 'Défaut moteur convoyeur (O_V_MoteurConvoyeur)',1),
(4, 'A.4002', 'Défaut capteur tendeur ruban (I_CptTendeurRuban)',2),
(4, 'A.4003', 'Défaut système déchargement additionnel (I_AddSysDechargement)',3);

-- Système 5: Défauts Robot
INSERT INTO Alertes (systeme_id, code_defaut, description,Colonne) VALUES
(5, 'A.5001', 'Défaut capteur avant plateau 1 (I_CptAvantPlateau1)',1),
(5, 'A.5002', 'Défaut capteur arrière plateau 1 (I_CptArrierePlateau1)',2),
(5, 'A.5003', 'Défaut capteur avant plateau 2 (I_CptAvantPlateau2)',3),
(5, 'A.5004', 'Défaut capteur arrière plateau 2 (I_CptArrierePlateau2)',4),
(5, 'A.5005', 'Défaut capteur avant plateau 3 (I_CptAvantPlateau3)',5),
(5, 'A.5006', 'Défaut capteur arrière plateau 3 (I_CptArrierePlateau3)',6),
(5, 'A.5007', 'Défaut capteur avant plateau 4 (I_CptAvantPlateau4)',7),
(5, 'A.5008', 'Défaut capteur arrière plateau 4 (I_CptArrierePlateau4)',8),
(5, 'A.5009', 'Défaut avance plateau 1 (O_V_AvancePlateaux1)',9),
(5, 'A.5010', 'Défaut recule plateau 1 (O_V_Reculeplateau1)',10),
(5, 'A.5011', 'Défaut avance plateau 2 (O_V_Avanceplateau2)',11),
(5, 'A.5012', 'Défaut recule plateau 2 (O_V_Reculeplateau2)',12),
(5, 'A.5013', 'Défaut avance plateau 3 (O_V_Avanceplateau3)',13),
(5, 'A.5014', 'Défaut recule plateau 3 (O_V_Reculeplateau3)',14),
(5, 'A.5015', 'Défaut avance plateau 4 (O_V_Avanceplateau4)',15),
(5, 'A.5016', 'Défaut recule plateau 4 (O_V_Reculeplateau4)',16),
(5, 'A.5017', 'Défaut capteur avant séparateur (I_CptAvantSep)',17),
(5, 'A.5018', 'Défaut capteur arrière séparateur (I_CptArrieresep)',18),
(5, 'A.5019', 'Défaut séparation avance (O_V_separationAvance)',19),
(5, 'A.5020', 'Défaut séparation recule (O_V_SeparationRecule)',20),
(5, 'A.5021', 'Défaut ouverture pince (O_V_Ouverturepince)',21),
(5, 'A.5022', 'Défaut fermeture pince (O_V_Fermeturepince)',22),
(5, 'A.5023', 'Défaut bouton plateau 1 (I_BtnPlateau1)',23),
(5, 'A.5024', 'Défaut bouton plateau 2 (I_BtnPlateau2)',24),
(5, 'A.5025', 'Défaut bouton plateau 3 (I_BtnPlateau3)',25),
(5, 'A.5026', 'Défaut bouton plateau 4 (I_BtnPlateau4)',26);

-- Système 6: Défauts Sécurité
INSERT INTO Alertes (systeme_id, code_defaut, description,Colonne) VALUES
(6, 'A.6001', 'Défaut détecteur de cycle (I_DCY)',1),
(6, 'A.6002', 'Défaut arrêt d''urgence (I_ARU)',2),
(6, 'A.6003', 'Défaut pressostat (I_Pressostat)',3),
(6, 'A.6004', 'Défaut sélecteur de mode (I_Selecteur)',4),
(6, 'A.6005', 'Défaut capteur porte 1 (I_CptPorte1)',5),
(6, 'A.6006', 'Défaut capteur porte 2 (I_CptPorte2)',6),
(6, 'A.6007', 'Défaut capteur porte 3 (I_CptPorte3)',7),
(6, 'A.6008', 'Défaut capteur porte chargement 1 (I_CptPortecharg1)',8),
(6, 'A.6009', 'Défaut capteur porte chargement 2 (I_CptPortecharg2)',9),
(6, 'A.6010', 'Défaut relais sécurité (O_V_ActvRelaissecurite)',10),
(6, 'A.6011', 'Défaut voyant défaut (O_V_VoyDefaut)',11),
(6, 'A.6012', 'Défaut voyant RV balise (O_V_RVBalise)',12),
(6, 'A.6013', 'Défaut mise sous pression (O_V_MiseSousPression)',13),
(6, 'A.6014', 'Défaut accrochage porte 1 (O_AccrochagePorte1)',14),
(6, 'A.6015', 'Défaut accrochage porte 2 (O_AccrochagePorte2)',15),
(6, 'A.6016', 'Défaut accrochage porte 3 (O_AccrochagePorte3)',16),
(6, 'A.6017', 'Défaut voyant vert porte 1 (O_Voyvertporte1)',17),
(6, 'A.6018', 'Défaut voyant vert porte 2 (O_Voyvertporte2)',18),
(6, 'A.6019', 'Température système élevée (SYS_TEMP)',19),
(6, 'A.6020', 'Tension hors limites (SYS_VOLT)',20),
(6, 'A.6021', 'Défaut communication (SYS_COMM)',21),
(6, 'A.6022', 'Charge CPU excessive (SYS_CPU)',22),
(6, 'A.6023', 'Mémoire insuffisante (SYS_MEM)',23);