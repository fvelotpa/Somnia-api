using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Email  destinatri (CRM2)
/// </summary>
[PrimaryKey("emd_id", "emd_riga", "codditt")]
[Index("emd_dest", Name = "emaildes_keysec")]
public partial class emailde
{
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// id della mail in Business
    /// </summary>
    [Key]
    public int emd_id { get; set; }

    /// <summary>
    /// email del destinatario
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string emd_dest { get; set; } = null!;

    /// <summary>
    /// Tipo destinatario  : T=to C=CC D = CCN (altre?)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string emd_tipodes { get; set; } = null!;

    /// <summary>
    /// riga ordinamento destinatari
    /// </summary>
    [Key]
    public int emd_riga { get; set; }

    /// <summary>
    /// nome operatore destinatario  (opnome)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? emd_opdest { get; set; }

    /// <summary>
    /// cod. lead destinatario (servirà?)
    /// </summary>
    public int emd_leaddest { get; set; }

    /// <summary>
    /// identificativo nell.organizazione del destinario
    /// </summary>
    public int emd_ogprogr { get; set; }

    /// <summary>
    /// nome esteso  del destinario
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? emd_nomedest { get; set; }

    /// <summary>
    /// tipo destinatario : I=interno E=esterno X=...
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string emd_tipodest { get; set; } = null!;

    /// <summary>
    /// cod.conto mittente (per le mail ricevute in Business) (se non c&apos;è installatocrm o cs)
    /// </summary>
    public int emd_contodest { get; set; }
}
