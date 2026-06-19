using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "ik_progr", "codditt")]
[Table("TTINTRAC")]
[Index("ik_conto", "ik_annpar", "ik_alfpar", "ik_numpar", Name = "TTINTRAC_keysec")]
public partial class TTINTRAC
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Num. progressivo
    /// </summary>
    [Key]
    public int ik_progr { get; set; }

    /// <summary>
    /// Cod. cli/for
    /// </summary>
    public int ik_conto { get; set; }

    /// <summary>
    /// Anno partita
    /// </summary>
    public short ik_annpar { get; set; }

    /// <summary>
    /// Alfa partita
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ik_alfpar { get; set; } = null!;

    /// <summary>
    /// Numero partita
    /// </summary>
    public int ik_numpar { get; set; }

    /// <summary>
    /// Tipo (Acquisti o Cessioni A/C)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ik_tipork { get; set; } = null!;

    /// <summary>
    /// Rettifiche (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ik_rettif { get; set; } = null!;

    /// <summary>
    /// Tipo rk. magazzino (non usato per ora)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ik_mmtipork { get; set; } = null!;

    /// <summary>
    /// Anno pres.
    /// </summary>
    public short ik_annopres { get; set; }

    /// <summary>
    /// Trim. presentazione
    /// </summary>
    public short ik_trimpres { get; set; }

    /// <summary>
    /// Mese presentazione
    /// </summary>
    public short ik_mesepres { get; set; }

    /// <summary>
    /// Anno rif. (rettifiche)
    /// </summary>
    public short ik_annorif { get; set; }

    /// <summary>
    /// Trim. rif. (rettifiche)
    /// </summary>
    public short ik_trimrif { get; set; }

    /// <summary>
    /// Mese rif. (rettifiche)
    /// </summary>
    public short ik_meserif { get; set; }

    /// <summary>
    /// Natura transaz.
    /// </summary>
    public short ik_codntra { get; set; }

    /// <summary>
    /// Regime statistico
    /// </summary>
    public short ik_codrsta { get; set; }

    /// <summary>
    /// Modalità trasporto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ik_codmpor { get; set; } = null!;

    /// <summary>
    /// Cod. nom. combinata (taric)
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string ik_codnomc { get; set; } = null!;

    /// <summary>
    /// Importo in lire o euro
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ik_importo { get; set; }

    /// <summary>
    /// Valore statistico
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ik_valstat { get; set; }

    /// <summary>
    /// Cod. valuta
    /// </summary>
    public short ik_codvalu { get; set; }

    /// <summary>
    /// Cambio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ik_cambio { get; set; }

    /// <summary>
    /// Importo in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ik_impval { get; set; }

    /// <summary>
    /// Massa in Kg
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ik_massakg { get; set; }

    /// <summary>
    /// Massa/quant. in 2.a un.mis.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ik_massaum2 { get; set; }

    /// <summary>
    /// Paese destin. (per cessioni)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string ik_paedest { get; set; } = null!;

    /// <summary>
    /// Provincia origine (per cessioni)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string ik_proorig { get; set; } = null!;

    /// <summary>
    /// Paese provenienza (per acquisti)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string ik_paeprov { get; set; } = null!;

    /// <summary>
    /// Paese origine (per acquisti)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string ik_paeorig { get; set; } = null!;

    /// <summary>
    /// Provincia destinazione (per acquisti)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string ik_prodest { get; set; } = null!;

    /// <summary>
    /// Anno elenco
    /// </summary>
    public short ik_annoel { get; set; }

    /// <summary>
    /// Num. elenco
    /// </summary>
    public int ik_numel { get; set; }

    /// <summary>
    /// Riga elenco (per ora non gest)
    /// </summary>
    public int ik_rigael { get; set; }

    /// <summary>
    /// Data reg. contab. (per ora non gest.)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ik_pndatreg { get; set; }

    /// <summary>
    /// Num. reg. contab. (per ora non gest.)
    /// </summary>
    public int ik_pnnumreg { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ik_descr1 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? ik_desntra { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? ik_desrsta { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? ik_desmpor { get; set; }

    [StringLength(90)]
    [Unicode(false)]
    public string? ik_desnomc { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? ik_desvalu { get; set; }

    [StringLength(16)]
    [Unicode(false)]
    public string? ik_codfisc { get; set; }

    /// <summary>
    /// Paese di origine per cessioni (dal 2022)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ik_paeorigv { get; set; }
}
