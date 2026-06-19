using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Classi di Contabilita&apos; analitica
/// </summary>
[PrimaryKey("tb_codclca", "codditt")]
[Table("tabclca")]
public partial class tabclca
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Classe
    /// </summary>
    [Key]
    public short tb_codclca { get; set; }

    /// <summary>
    /// Descrizione Classe
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desclca { get; set; }

    /// <summary>
    /// Identif. gruppo (1=att 2=pass 3=costi 4=Ricavi)
    /// </summary>
    public short tb_gruclca { get; set; }

    /// <summary>
    /// Struttura S=CCCMMSSSS o A=CCMMSSSSS C=CCMSSSSSS D=CCCMSSSSS
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_struttura { get; set; } = null!;
}
