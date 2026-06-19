using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tab.SM: Tipo servizio
/// </summary>
[PrimaryKey("tb_codtpse", "tb_anno")]
[Table("tabtpse")]
public partial class tabtpse
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codtpse { get; set; }

    /// <summary>
    /// Anno di competenza
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_destpse { get; set; }
}
