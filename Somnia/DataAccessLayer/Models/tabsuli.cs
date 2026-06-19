using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Liste di relazioni (SU)
/// </summary>
[Table("tabsuli")]
public partial class tabsuli
{
    /// <summary>
    /// Cod. lista relazioni (non significativo)
    /// </summary>
    [Key]
    public int tb_codsuli { get; set; }

    /// <summary>
    /// Descr. lista relazioni (quello che l&apos;utente vede)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_dessuli { get; set; }

    /// <summary>
    /// lista  privata? (se N = pubblica, S=privata)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_listapriv { get; set; } = null!;

    /// <summary>
    /// nome operatore (solo per le liste private)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_coperat { get; set; }
}
