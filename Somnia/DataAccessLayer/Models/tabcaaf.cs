using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Codici Caf/Intermediari
/// </summary>
[Table("tabcaaf")]
public partial class tabcaaf
{
    /// <summary>
    /// Codice Caf/Intermediario
    /// </summary>
    [Key]
    public short tb_codcaaf { get; set; }

    /// <summary>
    /// Codice anagrafica Caf/Intermediario
    /// </summary>
    public int tb_anacaf { get; set; }

    /// <summary>
    /// Codice anagrafica direttore CAF/profess. o responsabile
    /// </summary>
    public int tb_anaprof { get; set; }

    /// <summary>
    /// Numero di iscrizione all&apos;albo
    /// </summary>
    public short tb_numalb { get; set; }

    /// <summary>
    /// Tipo caf (D=pensionati/I=imprese/N=intermediario)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tpcaf { get; set; } = null!;

    /// <summary>
    /// Identificativo utente Entratel (solo per multiutenza)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? tb_utentr { get; set; }

    /// <summary>
    /// Firma intermediario
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_firma { get; set; }

    /// <summary>
    /// Radice iniziale nome file telematico 730
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tb_nom730 { get; set; } = null!;

    /// <summary>
    /// Radice iniziale nome file telematico 740
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tb_nom740 { get; set; } = null!;

    /// <summary>
    /// Radice iniziale nome file telematico 750
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tb_nom750 { get; set; } = null!;

    /// <summary>
    /// Radice iniziale nome file telematico 760
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tb_nom760 { get; set; } = null!;

    /// <summary>
    /// Radice iniziale nome file telematico 770
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tb_nom770 { get; set; } = null!;

    /// <summary>
    /// Radice iniziale nome file telematico IVA annuale
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tb_nomIVA { get; set; } = null!;

    /// <summary>
    /// Radice iniziale nome file telematico IVA periodica
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tb_nomPER { get; set; } = null!;

    /// <summary>
    /// Numero ultimo invio file telematico 730
    /// </summary>
    public short tb_num730 { get; set; }

    /// <summary>
    /// Numero ultimo invio file telematico 740
    /// </summary>
    public short tb_num740 { get; set; }

    /// <summary>
    /// Numero ultimo invio file telematico 750
    /// </summary>
    public short tb_num750 { get; set; }

    /// <summary>
    /// Numero ultimo invio file telematico 760
    /// </summary>
    public short tb_num760 { get; set; }

    /// <summary>
    /// Numero ultimo invio file telematico 770
    /// </summary>
    public short tb_num770 { get; set; }

    /// <summary>
    /// Numero ultimo invio file telematico IVA
    /// </summary>
    public short tb_numIVA { get; set; }

    /// <summary>
    /// Numero ultimo invio file telematico PER
    /// </summary>
    public short tb_numPER { get; set; }
}
