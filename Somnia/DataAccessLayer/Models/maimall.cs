using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Allegati a azioni massive mailing/fax
/// </summary>
[PrimaryKey("ma_codmaim", "ma_riga", "codditt")]
[Table("maimall")]
public partial class maimall
{
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// id della azione mailing faxing massivo
    /// </summary>
    [Key]
    public int ma_codmaim { get; set; }

    /// <summary>
    /// riga ordinamento allegati
    /// </summary>
    [Key]
    public int ma_riga { get; set; }

    /// <summary>
    /// nome della cartella del server (path relativa)
    /// </summary>
    [StringLength(255)]
    public string? ma_folder { get; set; }

    /// <summary>
    /// nome del file
    /// </summary>
    [StringLength(255)]
    public string ma_nomf { get; set; } = null!;

    /// <summary>
    /// Tipo allegato D= doc word P=pdf A=altro
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ma_tipoall { get; set; } = null!;
}
