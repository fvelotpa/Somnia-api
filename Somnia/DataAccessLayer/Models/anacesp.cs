using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagr. cespiti
/// </summary>
[PrimaryKey("ae_codcesp", "codditt")]
[Table("anacesp")]
public partial class anacesp
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. cespite
    /// </summary>
    [Key]
    public int ae_codcesp { get; set; }

    /// <summary>
    /// Descr. cespite
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ae_descr1 { get; set; } = null!;

    /// <summary>
    /// Descr. cespite (2)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ae_descr2 { get; set; }

    /// <summary>
    /// Descr. cespite (2)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ae_descr3 { get; set; }

    /// <summary>
    /// Cod. cat. cespite (=raggruppamento)
    /// </summary>
    public short ae_codcace { get; set; }

    /// <summary>
    /// Spese di manutenzione eccedenti il 5% (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ae_speseman { get; set; } = null!;

    /// <summary>
    /// Possibile ammortamento (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ae_ammtok { get; set; } = null!;

    /// <summary>
    /// Possibile ammortamento anticipato (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ae_ammant { get; set; } = null!;

    /// <summary>
    /// Possibile ammortamento accellerato (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ae_ammacc { get; set; } = null!;

    /// <summary>
    /// Possibile ammortamento ridotto (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ae_ammrid { get; set; } = null!;

    /// <summary>
    /// Amm. fiscale dimezzato nel primo anno (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ae_fisdim { get; set; } = null!;

    /// <summary>
    /// Tipo Ammort. civilistco nel primo anno (S/N/M)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ae_cividim { get; set; } = null!;

    /// <summary>
    /// Aliquota ammortamento normale (fiscale)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ae_alminis { get; set; }

    /// <summary>
    /// Aliquota amm. anticipato (fiscale)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ae_alantic { get; set; }

    /// <summary>
    /// Aliquota amm. accellerato (fiscale)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ae_alamacc { get; set; }

    /// <summary>
    /// Aliquota amm. ridotto (fiscale)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ae_alamrid { get; set; }

    /// <summary>
    /// Aliquota ammortamento normale (civilistico)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ae_civalminis { get; set; }

    /// <summary>
    /// Aliquota amm. anticipato (civilistico)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ae_civalantic { get; set; }

    /// <summary>
    /// Aliquota amm. accellerato (civilistico)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ae_civalamacc { get; set; }

    /// <summary>
    /// Aliquota amm. ridotto (civilistico)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ae_civalamrid { get; set; }

    /// <summary>
    /// Nuovo/usato (N/U)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ae_nuousa { get; set; } = null!;

    /// <summary>
    /// Status cespite (1=in uso 2=estinto 3=ceduto 4=disinvestito 5=non ancora in uso)
    /// </summary>
    public short ae_status { get; set; }

    /// <summary>
    /// % indeducib. fiscale (uso promiscuo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ae_percindfisc { get; set; }

    /// <summary>
    /// Importo massimo deduc. fiscale (uso promiscuo) utilizzato solo se non idicato limite uso promiscuo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ae_maxdedfisc { get; set; }

    /// <summary>
    /// Anno di acquisizione (obsoleto: sostituito da data di acquisto)
    /// </summary>
    public short ae_annoacq { get; set; }

    /// <summary>
    /// Anno di inizio utilizzazione  (obsoleto: sostituito da data di inizio utilizzaione)
    /// </summary>
    public short ae_aniniz { get; set; }

    /// <summary>
    /// Cod. cespite principale di rif. (per gli accessori e le riparazioni)
    /// </summary>
    public int ae_codcepr { get; set; }

    /// <summary>
    /// Status civilistico (1=in uso 2=estinto 3=ceduto 4=disinvestito 5=non ancora in uso)
    /// </summary>
    public short ae_civstatus { get; set; }

    /// <summary>
    /// Tipo ammortamento fiscale (1=normale, 2=anticipato, 3=accell. 4=ridotto, 5 =simulato, 6=mannaia)
    /// </summary>
    public short ae_tipoamm { get; set; }

    /// <summary>
    /// Tipo ammortamento civilistico (1=normale 2=antic. 3=acc. 4=ridotto 5 =simulato, 6=mannaia)
    /// </summary>
    public short ae_civtipoamm { get; set; }

    /// <summary>
    /// matricola/serial number
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? ae_matric { get; set; }

    /// <summary>
    /// Locazione (dove risiede il cespite) (da anazul) (fin qui 8.0......)
    /// </summary>
    public int ae_locaz { get; set; }

    /// <summary>
    /// Tipo P=principale, A=accessorio R=riparazione L=leasing (?)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ae_tipoce { get; set; } = null!;

    /// <summary>
    /// gruppo/specie/punto della tabella ministeriale (tabpuce)
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string ae_punto { get; set; } = null!;

    /// <summary>
    /// tipo bene Mobile/Immateriale/B=immobile /A=avviamento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ae_tipbene { get; set; } = null!;

    /// <summary>
    /// Aliquota amm. simulato (fiscale)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ae_alsim { get; set; }

    /// <summary>
    /// Aliquota amm. simulato (civilistico)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ae_civalsim { get; set; }

    /// <summary>
    /// Aliquota amm.orgine (dalla tabella min. originaria)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ae_alorig { get; set; }

    /// <summary>
    /// Uso promiscuo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ae_usoprom { get; set; } = null!;

    /// <summary>
    /// cod. limite uso promiscuo (tablmup) solo se promiscuo
    /// </summary>
    public short ae_codlmup { get; set; }

    /// <summary>
    /// Spesabile nell&apos;anno, fiscale (&lt;milione) (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ae_spesab { get; set; } = null!;

    /// <summary>
    /// Spesabile nell&apos;anno, civilistico (&lt;milione) (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ae_civspesab { get; set; } = null!;

    /// <summary>
    /// Conto del cespite (anagra)
    /// </summary>
    public int ae_conto { get; set; }

    /// <summary>
    /// Perc. manutenz. e riparazione (es. 5%)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ae_percmr { get; set; }

    /// <summary>
    /// Soggetto a canone manutenzione  (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ae_soggcanm { get; set; } = null!;

    /// <summary>
    /// Investimenti (S/N) (tremonti Bis) - non usato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ae_investim { get; set; } = null!;

    /// <summary>
    /// Agevolato L.388 (S/N) - non usato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ae_agev388 { get; set; } = null!;

    /// <summary>
    /// Ricavometro/studi (S/N) - non usato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ae_ricavstu { get; set; } = null!;

    /// <summary>
    /// cod. tabella contabilizz. cespiti (tabcoce)
    /// </summary>
    public short ae_coce { get; set; }

    /// <summary>
    /// cod. tipologia cespiti  (tabtpce)
    /// </summary>
    public short ae_codtpce { get; set; }

    /// <summary>
    /// Data di acquisizione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ae_dataacq { get; set; }

    /// <summary>
    /// Data di inizio utilizzazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ae_datainiz { get; set; }

    /// <summary>
    /// tipo minor calcolo/utilizzo (0=minor calcolo, quota persa 1=minor utilizzo, no quota persa ) peril trattamento di % amm. inf. al minimo
    /// </summary>
    public short ae_mincalcut { get; set; }

    /// <summary>
    /// superammortametno: (0 = non superammortamento, 140, 120, ecc...)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ae_supamm { get; set; }

    /// <summary>
    /// Costi manutenzione straordinaria/Incrementi su beni di terzi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ae_costimanstraor { get; set; } = null!;

    /// <summary>
    /// Data fine contratto di utilizzo dei beni di terzi
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ae_datafincontr { get; set; }

    [ForeignKey("ae_codcace")]
    [InverseProperty("anacesps")]
    public virtual tabcace ae_codcaceNavigation { get; set; } = null!;

    [InverseProperty("anacesp")]
    public virtual ICollection<anaccen> anaccens { get; set; } = new List<anaccen>();

    [InverseProperty("anacesp")]
    public virtual ICollection<movcesp> movcesps { get; set; } = new List<movcesp>();
}
