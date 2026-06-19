using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Banche (nostre banche)
/// </summary>
[PrimaryKey("tb_codbanc", "codditt")]
[Table("tabbanc")]
public partial class tabbanc
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice banca
    /// </summary>
    [Key]
    public short tb_codbanc { get; set; }

    /// <summary>
    /// Denominazione Banca
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desbanc { get; set; }

    /// <summary>
    /// Conto (del piano dei conti)
    /// </summary>
    public int tb_conbanc { get; set; }

    /// <summary>
    /// Cod. Abi
    /// </summary>
    public int tb_abi { get; set; }

    /// <summary>
    /// Cod. Cab
    /// </summary>
    public int tb_cab { get; set; }

    /// <summary>
    /// Cod. sia
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? tb_rifriba { get; set; }

    /// <summary>
    /// Num. conto corrente
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? tb_csbf { get; set; }

    /// <summary>
    /// Fido massimo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_fido { get; set; }

    /// <summary>
    /// Importo per tenuta conto trim.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_tenutcc { get; set; }

    /// <summary>
    /// Numero Operazioni Comprese
    /// </summary>
    public short tb_opcompr { get; set; }

    /// <summary>
    /// Commissione di Max. scoperto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_maxscop { get; set; }

    /// <summary>
    /// Spese per operazione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_speseop { get; set; }

    /// <summary>
    /// Importo Bolli
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_impboll { get; set; }

    /// <summary>
    /// Tipo di accredito interessi
    /// </summary>
    public short tb_accinat { get; set; }

    /// <summary>
    /// Perc. di ritenuta fiscale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_ritfisc { get; set; }

    /// <summary>
    /// Tipo di addebito interessi passivi
    /// </summary>
    public short tb_addimpa { get; set; }

    /// <summary>
    /// Tipo di rapporto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tiprap { get; set; } = null!;

    /// <summary>
    /// data ultima chiusura
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtulchiu { get; set; }

    /// <summary>
    /// data ultimo add. interessi
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtuladint { get; set; }

    /// <summary>
    /// data ultimo accr. interessi
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtulacint { get; set; }

    /// <summary>
    /// Commissione di Max. scoperto per oltre scglione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_maxscop2 { get; set; }

    /// <summary>
    /// Importo scaglione per com. max scop.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_scaglcms { get; set; }

    /// <summary>
    /// Importo scaglione per cons. media 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_scaglconsm1 { get; set; }

    /// <summary>
    /// Importo scaglione per cons. media 2
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_scaglconsm2 { get; set; }

    /// <summary>
    /// Saldo contabile all&apos;ultima chiusura
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_saldoulchiu { get; set; }

    /// <summary>
    /// Progr. Numeri dare all&apos;ultima chiusura
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_numdulchiu { get; set; }

    /// <summary>
    /// Progr. Numeri avere all&apos;ultima chiusura
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_numaulchiu { get; set; }

    /// <summary>
    /// Saldo valuta ultima chiusura
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_saldovalulch { get; set; }

    /// <summary>
    /// Spese chiusura conto annuali
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_spechiusann { get; set; }

    /// <summary>
    /// Saldo valuta ultima add. inter. pass
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_saldovalulad { get; set; }

    /// <summary>
    /// Saldo valuta ultima accr. int. attivi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_saldovalulac { get; set; }

    /// <summary>
    /// Denominazione Banca 2.a parte
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desbanc2 { get; set; }

    /// <summary>
    /// Denominazione Banca 3.a parte
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desbanc3 { get; set; }

    /// <summary>
    /// IBAN (estero)
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? tb_iban { get; set; }

    /// <summary>
    /// Cin
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? tb_cin { get; set; }

    /// <summary>
    /// Prefisso IBAN (italia)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_prefiban { get; set; }

    /// <summary>
    /// Cod. banca Doc.Finance &apos; rel 17/net2012
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? tb_codbdoc { get; set; }

    /// <summary>
    /// Tipo Rapporto Doc.Finance &apos; net 2012
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_tiporapdf { get; set; }

    /// <summary>
    /// Saldo delle anticipazioni da c/sbf o simili a C/C alla data ultima chiusura
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_saldoanticipaz { get; set; }

    /// <summary>
    /// Conto (del piano dei conti) utilizzato per le anticipazioni sul c/c (impostaot solo sui conti tipo sbf / ant ita / ant estero. 0 sul c/c
    /// </summary>
    public int tb_conanticip { get; set; }

    /// <summary>
    /// banca cod. BIC/SWIFT
    /// </summary>
    [StringLength(14)]
    [Unicode(false)]
    public string? tb_swift { get; set; }

    /// <summary>
    /// RID: Indentificativo banca creditore/Codice CUC
    /// </summary>
    [StringLength(35)]
    [Unicode(false)]
    public string? tb_codcuc { get; set; }

    /// <summary>
    /// RID: Indentificativo creditore (normalmente &apos;IT&apos; + 2 byte checkdigit + 3 byte + CF/PIVA)
    /// </summary>
    [StringLength(35)]
    [Unicode(false)]
    public string? tb_rididcred { get; set; }

    [InverseProperty("tabbanc")]
    public virtual ICollection<condban> condbans { get; set; } = new List<condban>();

    [InverseProperty("tabbanc")]
    public virtual ICollection<tassi> tassis { get; set; } = new List<tassi>();
}
