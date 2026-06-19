using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("tabtpsc")]
public partial class tabtpsc
{
    /// <summary>
    /// Codice tipo status contatto
    /// </summary>
    [Key]
    public short tb_codtpsc { get; set; }

    /// <summary>
    /// Descrizione tipo status contatto
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_destpsc { get; set; } = null!;

    /// <summary>
    /// colore (per agenda) (defualt = bianco)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_color { get; set; }
}
