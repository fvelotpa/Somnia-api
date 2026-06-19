using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Documenti Car./Scar. Magazzino (testata)
/// </summary>
[PrimaryKey("tp_anno", "tp_serie", "tp_numdoc", "codditt")]
[Table("testpac")]
public partial class testpac
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Cliente/fornitore
    /// </summary>
    public int tp_conto { get; set; }

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short tp_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string tp_serie { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    [Key]
    public int tp_numdoc { get; set; }

    /// <summary>
    /// Data Documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tp_datdoc { get; set; }

    /// <summary>
    /// Riferimento
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tp_riferim { get; set; }

    /// <summary>
    /// Totale Colli
    /// </summary>
    public int tp_totcoll { get; set; }

    /// <summary>
    /// Peso lordo totale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tp_peso { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? tp_note { get; set; }

    /// <summary>
    /// Tot. peso netto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tp_pesonetto { get; set; }

    /// <summary>
    /// Tipo documento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tp_mmtipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    public short tp_mmanno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tp_mmserie { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    public int tp_mmnumdoc { get; set; }

    /// <summary>
    /// Cod. destinazione
    /// </summary>
    public int tp_coddest { get; set; }

    /// <summary>
    /// Cod. destin. 2
    /// </summary>
    public int tp_coddest2 { get; set; }

    /// <summary>
    /// Cod. vettore
    /// </summary>
    public short tp_codvett { get; set; }

    /// <summary>
    /// Cod. 2.o vettore
    /// </summary>
    public short tp_codvett2 { get; set; }

    /// <summary>
    /// Volume mc
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tp_totvolume { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tp_ultagg { get; set; }

    /// <summary>
    /// sblocca totali
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tp_sblocca { get; set; } = null!;
}
