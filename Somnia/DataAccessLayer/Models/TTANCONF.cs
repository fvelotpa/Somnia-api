using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "an_conto")]
[Table("TTANCONF")]
public partial class TTANCONF
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// cod. p dei conti
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string an_codpcon { get; set; } = null!;

    /// <summary>
    /// cod. p dei conti standard collegato
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string an_pdcbase { get; set; } = null!;

    /// <summary>
    /// Codice conto
    /// </summary>
    [Key]
    public int an_conto { get; set; }

    /// <summary>
    /// Codice conto di funzionamento
    /// </summary>
    public int an_funzion { get; set; }

    /// <summary>
    /// Voce Irap (0=non itenressa, else tabella genesys)
    /// </summary>
    public short an_voceirap { get; set; }

    /// <summary>
    /// Tipo variaz. Irap (0=non interessa, 1=in aumento-; 2=in diminuz. 3=var. in aum. + valore cont. 4=variaz. in dim.+ valore contab.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_varirap { get; set; } = null!;

    /// <summary>
    /// % variaz. Irap (se 0= 100%)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal an_pervari { get; set; }

    /// <summary>
    /// % inded. IRAP
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal an_indirap { get; set; }

    /// <summary>
    /// % inded. Imposte dirette per i redditi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal an_indiidd { get; set; }

    /// <summary>
    /// % inded. Imposte dirette per sit. economiche patrim.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal an_indiiddsit { get; set; }

    /// <summary>
    /// Az. di comodo (vedi tabella genesys) 0=non int.
    /// </summary>
    public short an_azcom { get; set; }

    /// <summary>
    /// Interessa Ricavometro imprese 1=si 0=non int.
    /// </summary>
    public short an_ricmimp { get; set; }

    /// <summary>
    /// Interessa Ricavometro professionisti 1=si 0=non int.
    /// </summary>
    public short an_ricmpro { get; set; }

    /// <summary>
    /// Studi settore imprese 1=si 0=non int. 2=punto/att, 3=studi e punto/att.
    /// </summary>
    public short an_stseimp { get; set; }

    /// <summary>
    /// Studi settore professionisti 1=si 0=non int. 2=punto/att, 3=studi e punto/att.
    /// </summary>
    public short an_stsepro { get; set; }
}
