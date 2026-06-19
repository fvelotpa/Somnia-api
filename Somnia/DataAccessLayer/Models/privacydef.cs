using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Definizione combo privacy
/// </summary>
[Table("privacydef")]
public partial class privacydef
{
    /// <summary>
    /// Codice posizione combo privacy 1-6 
    /// </summary>
    [Key]
    public short pd_codice { get; set; }

    /// <summary>
    /// Descrizione da mostrare nelle label delle anagrafiche
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string pd_descr { get; set; } = null!;

    /// <summary>
    /// Se il combo deve essere visibile all&apos;utente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pd_vis { get; set; } = null!;
}
