using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Punto Cassa
/// </summary>
[PrimaryKey("codditt", "tb_codrepc")]
[Table("tabrepc")]
public partial class tabrepc
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Punto Cassa
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string tb_codrepc { get; set; } = null!;

    /// <summary>
    /// Nome PC / Sessione terminal (per individuare l&apos;associazione fra PC e Punto Cassa da utilizzare)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_nomepc { get; set; } = null!;

    /// <summary>
    /// Descrizione punto cassa
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desrepc { get; set; }

    /// <summary>
    /// Stampante di default per PC
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_stampd { get; set; }

    /// <summary>
    /// Codice reparto
    /// </summary>
    public int tb_codrere { get; set; }

    /// <summary>
    /// Codice registratore di Cassa
    /// </summary>
    public int tb_codreec { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? tb_note { get; set; }

    /// <summary>
    /// Numero registro Iva
    /// </summary>
    public short tb_numregi { get; set; }

    /// <summary>
    /// Codice conto da movimentare in caso di movimenti di prelievo di cassa
    /// </summary>
    public int tb_prelcassacontrop { get; set; }

    /// <summary>
    /// Il punto cassa è fittizio, ha i permessi di accesso agli altri punti cassa.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_fittizio { get; set; } = null!;

    /// <summary>
    /// Configurazione POS
    /// </summary>
    public int tb_codcpos { get; set; }

    /// <summary>
    /// Filtro negozio fittizio
    /// </summary>
    public int tb_codneg { get; set; }

    /// <summary>
    /// Codice cassa automatica
    /// </summary>
    public short tb_codcaau { get; set; }
}
