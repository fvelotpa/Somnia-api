using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Classi di Contabilita&apos;
/// </summary>
[PrimaryKey("tb_codpcon", "tb_codclas")]
public partial class tabcla
{
    /// <summary>
    /// cod. p.dei conti
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string tb_codpcon { get; set; } = null!;

    /// <summary>
    /// Codice Classe
    /// </summary>
    [Key]
    public short tb_codclas { get; set; }

    /// <summary>
    /// Descrizione Classe
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desclas { get; set; }

    /// <summary>
    /// Codice Gruppo di Contabilita&apos;
    /// </summary>
    public short tb_gruclas { get; set; }

    /// <summary>
    /// moltiplicatore classe (1 + tanti zeri quanti sono i caratteri massimi della classe 10 o 100)
    /// </summary>
    public int tb_moltipl { get; set; }

    /// <summary>
    /// n. caratteri per il mastro (solo per PDC di tipo CCMMSSSSS, dove per alcune classi - es clienti e fornitori  - posso indicare che la struttura sarà CCMSSSSSS)
    /// </summary>
    public short tb_mastlen { get; set; }

    [ForeignKey("tb_codpcon, tb_gruclas")]
    [InverseProperty("tabclas")]
    public virtual tabgruc tabgruc { get; set; } = null!;

    [InverseProperty("tabcla")]
    public virtual ICollection<tabmast> tabmasts { get; set; } = new List<tabmast>();
}
