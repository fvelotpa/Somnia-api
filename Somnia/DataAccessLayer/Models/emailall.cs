using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Email  destinatri (CRM2)
/// </summary>
[PrimaryKey("ema_id", "ema_riga", "codditt")]
[Table("emailall")]
[Index("ema_nomf", Name = "emailall_keysec")]
public partial class emailall
{
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// id della mail in Business
    /// </summary>
    [Key]
    public int ema_id { get; set; }

    /// <summary>
    /// riga ordinamento allegati
    /// </summary>
    [Key]
    public int ema_riga { get; set; }

    /// <summary>
    /// nome della cartella del server (path relativa)
    /// </summary>
    [StringLength(255)]
    public string? ema_folder { get; set; }

    /// <summary>
    /// nome del file
    /// </summary>
    [StringLength(255)]
    public string ema_nomf { get; set; } = null!;

    /// <summary>
    /// Tipo allegato D= doc word P=pdf A=altro
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ema_tipoall { get; set; } = null!;

    /// <summary>
    /// Content-ID, utilizzato per indicare se l&apos;allegato è utilizzato internamente all&apos;e-mail
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ema_cid { get; set; }
}
