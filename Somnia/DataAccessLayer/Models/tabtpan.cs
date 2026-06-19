using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipo anagrafica
/// </summary>
[Table("tabtpan")]
public partial class tabtpan
{
    /// <summary>
    /// Codice tipo anagrafica
    /// </summary>
    [Key]
    public short tb_codtpan { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_destpan { get; set; }

    /// <summary>
    /// Descrizione per firma
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_firma { get; set; }

    /// <summary>
    /// Tipo anagrafica
    /// </summary>
    public short tb_tipoan { get; set; }

    /// <summary>
    /// Codice carica
    /// </summary>
    public short tb_carica { get; set; }
}
