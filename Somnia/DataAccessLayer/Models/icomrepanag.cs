using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "iva_numdato", "iva_tipodato", "iva_nome")]
[Table("icomrepanag")]
public partial class icomrepanag
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// numero dato
    /// </summary>
    [Key]
    public short iva_numdato { get; set; }

    /// <summary>
    /// tipo dato (C=campo, T=tabella)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string iva_tipodato { get; set; } = null!;

    /// <summary>
    /// nome dato
    /// </summary>
    [Key]
    [StringLength(100)]
    [Unicode(false)]
    public string iva_nome { get; set; } = null!;

    /// <summary>
    /// descrizione dato
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string iva_descrizione { get; set; } = null!;

    /// <summary>
    /// ordine
    /// </summary>
    public short iva_order { get; set; }

    /// <summary>
    /// ordine del padre
    /// </summary>
    public short iva_orderpadre { get; set; }

    /// <summary>
    /// da trasferire
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string iva_trasferire { get; set; } = null!;

    /// <summary>
    /// scelta obbligata
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string iva_sceltaobb { get; set; } = null!;
}
