using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Movimenti Intrastat
/// </summary>
[PrimaryKey("ik_progr", "codditt")]
[Table("intrac")]
[Index("ik_conto", "ik_annpar", "ik_alfpar", "ik_numpar", Name = "intrac_keysec")]
public partial class intrac
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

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
    /// Rettifica documento di periodo precedente (N=no retticica, S=rettifica periodo precedente, X=rettifica di documento non ancora presentato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ik_rettif { get; set; } = null!;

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
    /// Anno rif. (rettifiche beni e servizi)
    /// </summary>
    public short ik_annorif { get; set; }

    /// <summary>
    /// Trim. rif. (rettifiche beni)
    /// </summary>
    public short ik_trimrif { get; set; }

    /// <summary>
    /// Mese rif. (rettifiche beni)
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

    public int ik_rigael { get; set; }

    /// <summary>
    /// Data reg. CG (prinot)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ik_pndatreg { get; set; }

    /// <summary>
    /// Num. reg. CG (prinot)
    /// </summary>
    public int ik_pnnumreg { get; set; }

    /// <summary>
    /// solo valore statistico      ...... fino qui net 2011
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ik_solovalstat { get; set; } = null!;

    /// <summary>
    /// sezione 3 da rettificare: Sezione doganale (per rettifiche servizi)
    /// </summary>
    public int ik_sezdogrif { get; set; }

    /// <summary>
    /// sezione 3 da rettificare: Protocollo dichiarazione (per rettifiche servizi)
    /// </summary>
    public int ik_protrif { get; set; }

    /// <summary>
    /// sezione 3 da rettificare: progr. sezione 3 (per rettifiche servizi)
    /// </summary>
    public short ik_sez3rif { get; set; }

    /// <summary>
    /// Servizi: numero fattura
    /// </summary>
    public int ik_numfat { get; set; }

    /// <summary>
    /// Servizi: serie fattura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ik_alffat { get; set; } = null!;

    /// <summary>
    /// Servizi: data fattura
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ik_datfat { get; set; }

    /// <summary>
    /// Servizi: modalità di erogazione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ik_coderog { get; set; } = null!;

    /// <summary>
    /// Servizi: modalità di incasso
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ik_codmodi { get; set; } = null!;

    /// <summary>
    /// Servizi:paese di pagamento
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string ik_paepag { get; set; } = null!;

    /// <summary>
    /// Tipork documento di magazzino (testmag)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ik_tmtipork { get; set; } = null!;

    /// <summary>
    /// anno documento di magazzino (testmag)
    /// </summary>
    public short ik_tmanno { get; set; }

    /// <summary>
    /// serie documento di magazzino (testmag)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ik_tmserie { get; set; } = null!;

    /// <summary>
    /// numero documento di magazzino (testmag)
    /// </summary>
    public int ik_tmnumdoc { get; set; }

    /// <summary>
    /// progressivo sez. 3 di presentazione
    /// </summary>
    public short ik_prog3pres { get; set; }

    /// <summary>
    /// Sezione doganale presentazione
    /// </summary>
    public int ik_sezdog { get; set; }

    /// <summary>
    /// Cod. fiscale soggetto
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string ik_codfis { get; set; } = null!;

    /// <summary>
    /// Paese di origine per cessioni (dal 2022)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ik_paeorigv { get; set; }

    /// <summary>
    /// tipo operazione Call Of Stock
    /// </summary>
    public short ik_coftipoop { get; set; }

    /// <summary>
    /// Cod. cli/for 2 Call Of Stock
    /// </summary>
    public int ik_cofconto2 { get; set; }

    /// <summary>
    /// Cod. fiscale soggetto 2 Call Of Stock
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string ik_cofcodfis2 { get; set; } = null!;
}
