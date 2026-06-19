using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Contratti (NTS CRM) (sia riv che u.f.)
/// </summary>
[PrimaryKey("nnc_numcontr", "codditt")]
[Table("nncontras")]
public partial class nncontra1
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// numero contratto
    /// </summary>
    [Key]
    public int nnc_numcontr { get; set; }

    /// <summary>
    /// commessa (per colleg. a contab. analitica)
    /// </summary>
    public int nnc_commeca { get; set; }

    /// <summary>
    /// cod. cliente/fornitore a cui fatturare i canoni
    /// </summary>
    public int nnc_conto { get; set; }

    /// <summary>
    /// cod. destinazione/indirizzo/ubicazione
    /// </summary>
    public int nnc_coddest { get; set; }

    /// <summary>
    /// cod. tipo contratto (tabnntc)
    /// </summary>
    public int nnc_codnntc { get; set; }

    /// <summary>
    /// cod tipologia per campi speciali contratto
    /// </summary>
    public short nnc_codtipa { get; set; }

    /// <summary>
    /// note varie (es. : cosa è compreso e cosa non)
    /// </summary>
    [Unicode(false)]
    public string? nnc_note { get; set; }

    /// <summary>
    /// tipo contratto :P=principale S=sostitutivo temporaneo I=integrativo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnc_tipocon { get; set; } = null!;

    /// <summary>
    /// n. contratto principale
    /// </summary>
    public int nnc_ncontrpr { get; set; }

    /// <summary>
    /// Stato contratto C=in corso, S=sospeso, D=disdettato A=in corso di attivazione Z=scaduto X=sostituito
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnc_status { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string nnc_fatturato { get; set; } = null!;

    public short nnc_codpaga { get; set; }

    /// <summary>
    /// Tipo determinaz. canoni : S/A (S=sintetico, sulla testata, A=sulle righe , M = analitico con fatt.sint)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnc_tpdetcan { get; set; } = null!;

    /// <summary>
    /// Durata contratto (rif. valore canone)  A=anno S=semestre Q=quadrinestre T=trimestre B=Bimestre M=mese
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnc_durata { get; set; } = null!;

    /// <summary>
    /// numero anni durata
    /// </summary>
    public short nnc_duranni { get; set; }

    public short nnc_annocorr { get; set; }

    public short nnc_percorr { get; set; }

    /// <summary>
    /// Fatturare i ratei nel 1.o periodo ? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnc_fatratei { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string nnc_periodfc { get; set; } = null!;

    /// <summary>
    /// data stipula contratto
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nnc_datastip { get; set; }

    /// <summary>
    /// data decorrenza nel 1.o anno
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nnc_datadec1 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? nnc_datadec { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? nnc_datascad { get; set; }

    /// <summary>
    /// data scadenza del contratto (finale)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nnc_datascan { get; set; }

    /// <summary>
    /// data disdetta (solo se disdettato)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nnc_datdisd { get; set; }

    /// <summary>
    /// Data massima per recesso contratto (=per disdetta)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nnc_dtmaxd { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? nnc_dtultf { get; set; }

    [Column(TypeName = "money")]
    public decimal nnc_canoneac { get; set; }

    [Column(TypeName = "money")]
    public decimal nnc_canonead { get; set; }

    /// <summary>
    /// nuovo numero contratto (per i contratti sostituiti)
    /// </summary>
    public int nnc_newcontr { get; set; }

    public short nnc_codcage { get; set; }

    public short nnc_codcage2 { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? nnc_descanf { get; set; }

    /// <summary>
    /// servizio sospeso / bloccata S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnc_assbloc { get; set; } = null!;

    /// <summary>
    /// flag 1 S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnc_flag1 { get; set; } = null!;

    /// <summary>
    /// flag 2 S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnc_flag2 { get; set; } = null!;

    /// <summary>
    /// Codice Iva
    /// </summary>
    public short nnc_codiva { get; set; }

    /// <summary>
    /// Cod. Contropartita vend/acq.
    /// </summary>
    public short nnc_controp { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnc_provv { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnc_provv2 { get; set; }

    /// <summary>
    /// cod. abi (per gest. appoggio su banca diversa da quella in anagrafica)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnc_vprovv { get; set; }

    /// <summary>
    /// cod. cab (per gest. appoggio su banca diversa da quella in anagrafica)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnc_vprovv2 { get; set; }

    /// <summary>
    /// Codice Centro (C.A.)
    /// </summary>
    public int nnc_codcena { get; set; }

    /// <summary>
    /// cod. conto di CA
    /// </summary>
    public int nnc_contocontr { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? nnc_pathfile { get; set; }

    /// <summary>
    /// data ultima operazione di modifica/inserimento (agg in automatico al salvataggio)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime nnc_ultagg { get; set; }

    /// <summary>
    /// nome operatore ultimo
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string nnc_opnome { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal nnc_canonean { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? nnc_dtfcultf { get; set; }

    /// <summary>
    /// operatore (tecnico) abituale
    /// </summary>
    public int nnc_opabit { get; set; }

    /// <summary>
    /// data inizio blocco assistenza (se spuntato nnc_assbloc)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nnc_dtinibl { get; set; }

    /// <summary>
    /// cod articolo del canone (assistenza o noleggio) per la prima riga della fattura
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? nnc_cartcanas { get; set; }

    /// <summary>
    /// Attivo (C) o Passivo (F) ; contratto  cliente / fornitore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnc_clifor { get; set; } = null!;

    /// <summary>
    /// Codice CUP
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? nnc_cup { get; set; }

    /// <summary>
    /// Codice CIG
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? nnc_cig { get; set; }

    /// <summary>
    /// Riferimento ordine Pubblica amministrazione
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? nnc_riferimpa { get; set; }

    /// <summary>
    /// cod. divisione CA2
    /// </summary>
    public short nnc_coddivi { get; set; }

    /// <summary>
    /// cod cliente CA2
    /// </summary>
    public int nnc_codcli { get; set; }

    /// <summary>
    /// cod. stabilimento CA2
    /// </summary>
    public int nnc_codstab { get; set; }

    /// <summary>
    /// Cod. valuta
    /// </summary>
    public short nnc_codvalu { get; set; }

    public short nnc_codcage3 { get; set; }

    public short nnc_codcage4 { get; set; }

    public short nnc_codcage5 { get; set; }

    [Column(TypeName = "money")]
    public decimal nnc_vprovv3 { get; set; }

    [Column(TypeName = "money")]
    public decimal nnc_vprovv4 { get; set; }

    [Column(TypeName = "money")]
    public decimal nnc_vprovv5 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnc_provv3 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnc_provv4 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnc_provv5 { get; set; }

    /// <summary>
    /// Tipo bolla/fattura contratto
    /// </summary>
    public short nnc_tipobf { get; set; }

    /// <summary>
    /// Sottocommessa
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string nnc_subcommeca { get; set; } = null!;

    /// <summary>
    /// Numero di mesi con rinnovo multimese
    /// </summary>
    public short nnc_nmultimese { get; set; }
}
