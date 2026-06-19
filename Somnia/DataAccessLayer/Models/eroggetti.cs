using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Definizione Oggetti del Database
/// </summary>
[Table("eroggetti")]
public partial class eroggetti
{
    /// <summary>
    /// Progressivo Oggetto
    /// </summary>
    [Key]
    public int eog_id { get; set; }

    /// <summary>
    /// Descrizione Oggetto
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? eog_descr { get; set; }

    /// <summary>
    /// Nome Tabella di Business collegata all&apos;oggetto
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string eog_tabella { get; set; } = null!;

    /// <summary>
    /// L&apos;oggetto è una chiave primaria (S=Si, N=No)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string eog_pk { get; set; } = null!;

    /// <summary>
    /// Oggetto personalizzato (S=Si, N=No)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string eog_pers { get; set; } = null!;
}
