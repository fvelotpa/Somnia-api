using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("TTKEYS")]
[Index("ke_progr", Name = "TTKEYS_lc_progr", IsUnique = true)]
public partial class TTKEY
{
    public int instid { get; set; }

    /// <summary>
    /// Cod. ditta
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo record
    /// </summary>
    [Key]
    public long ke_progr { get; set; }

    /// <summary>
    /// Tipo record
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ke_tipo { get; set; }

    /// <summary>
    /// Codice lead
    /// </summary>
    public int ke_lead { get; set; }

    /// <summary>
    /// Codice conto
    /// </summary>
    public int ke_conto { get; set; }

    /// <summary>
    /// Codice destinazione
    /// </summary>
    public int ke_coddest { get; set; }

    /// <summary>
    /// Tipo documento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ke_tipork { get; set; }

    /// <summary>
    /// Anno
    /// </summary>
    public short ke_anno { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ke_serie { get; set; }

    /// <summary>
    /// Numero documento
    /// </summary>
    public int ke_numdoc { get; set; }

    /// <summary>
    /// Versione
    /// </summary>
    public int ke_vers { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    public int ke_riga { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    public int ke_rigaa { get; set; }

    /// <summary>
    /// Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ke_codart { get; set; }

    /// <summary>
    /// fase
    /// </summary>
    public short ke_fase { get; set; }

    /// <summary>
    /// Data registrazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ke_datreg { get; set; }

    /// <summary>
    /// Numero registrazione
    /// </summary>
    public int ke_numreg { get; set; }

    /// <summary>
    /// Riga registrazione
    /// </summary>
    public int ke_rigareg { get; set; }

    /// <summary>
    /// Anno partita
    /// </summary>
    public short ke_annpar { get; set; }

    /// <summary>
    /// Serie partita
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ke_alfpar { get; set; }

    /// <summary>
    /// Numero partita
    /// </summary>
    public int ke_numpar { get; set; }

    /// <summary>
    /// Numero rata
    /// </summary>
    public short ke_numrata { get; set; }

    /// <summary>
    /// Reg. integrativa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ke_integr { get; set; } = null!;

    /// <summary>
    /// Progr. opportun
    /// </summary>
    public int ke_olprogr { get; set; }

    [Column(TypeName = "money")]
    public decimal ke_importo { get; set; }

    [Column(TypeName = "money")]
    public decimal ke_impval { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? ke_descr { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? ke_desint { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ke_datscad { get; set; }

    /// <summary>
    /// Tipo documento
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ke_descr1 { get; set; }

    /// <summary>
    /// Tipo documento
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ke_descr2 { get; set; }

    /// <summary>
    /// Tipo documento
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ke_descr3 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ke_data1 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ke_data2 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ke_data3 { get; set; }

    [Column(TypeName = "money")]
    public decimal ke_imp1 { get; set; }

    [Column(TypeName = "money")]
    public decimal ke_imp2 { get; set; }

    [Column(TypeName = "money")]
    public decimal ke_imp3 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_quant { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_quant2 { get; set; }

    [Unicode(false)]
    public string? ke_note { get; set; }

    /// <summary>
    /// Commessa di C.A.
    /// </summary>
    public int ke_commeca { get; set; }

    /// <summary>
    /// Subcommessa di C.A.
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? ke_subcommeca { get; set; }

    /// <summary>
    /// Numero di lotto
    /// </summary>
    public int ke_lotto { get; set; }

    /// <summary>
    /// ubic. dinamica
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? ke_ubicaz { get; set; }

    /// <summary>
    /// Cod. magazzino
    /// </summary>
    public short ke_magaz { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_esist01 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_esist02 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_esist03 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_esist04 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_esist05 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_esist06 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_esist07 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_esist08 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_esist09 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_esist10 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_esist11 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_esist12 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_esist13 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_esist14 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_esist15 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_esist16 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_esist17 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_esist18 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_esist19 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_esist20 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_esist21 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_esist22 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_esist23 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ke_esist24 { get; set; }

    /// <summary>
    /// Tipo documento
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ke_descr4 { get; set; }

    /// <summary>
    /// Tipo documento
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ke_descr5 { get; set; }

    /// <summary>
    /// Codice destinazione diversa lead (diverso da 0 se attivata l&apos;opzione per gestire le destinazioni diverse sui leads)
    /// </summary>
    public int ke_codleaddest { get; set; }
}
